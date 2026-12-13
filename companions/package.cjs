'use strict';
const fs = require('node:fs');
const path = require('node:path');
const os = require('node:os');
const {execFileSync} = require('node:child_process');
const {gzipSync} = require('node:zlib');
const {digest, safeName} = require('./runtime/source.cjs');
const root = path.resolve(__dirname, '..');
const output = path.join(root, 'artifacts', 'companions');
const git = (...args) => execFileSync('git', args, {cwd:root, windowsHide:true, encoding:'utf8'}).trim();
const revision = git('rev-parse', '--verify', 'HEAD');
const updated = git('log', '-1', '--format=%cI', revision);

function checkInputs() {
  if (!/^[a-f0-9]{40}$/.test(revision) || git('rev-parse','HEAD') !== revision ||
      git('status','--porcelain=v1','--untracked-files=no')) {
    throw Error('Save all tracked changes before packaging and keep the revision fixed.');
  }
}
function saveJson(file, value) {
  fs.writeFileSync(file, JSON.stringify(value) + '\n', {flag:'wx'});
}
function archive(stage) {
  const archiveFile = path.join(stage,'source.zip');
  git('archive','--format=zip','--output=' + archiveFile,revision);
  const zip = new (require('adm-zip'))(archiveFile);
  const manifest = {revision, updated, files:Object.create(null)};
  const contents = Object.create(null);
  const names = new Set();
  for (const entry of zip.getEntries()) {
    if (entry.isDirectory) continue;
    const name = entry.entryName;
    if (!safeName(name) || names.has(name.toLowerCase()) ||
        ((entry.attr >>> 16) & 0xf000) === 0xa000) throw Error('Unsafe source archive entry.');
    names.add(name.toLowerCase());
    const bytes = entry.getData();
    contents[name] = bytes.toString('base64');
    manifest.files[name] = digest(bytes);
  }
  for (const file of ['build.bat','build-installer.bat','scripts/Build.ps1','MaterialSettings.slnx']) {
    if (!manifest.files[file]) throw Error('Missing build input ' + file);
  }
  return {manifest, contents};
}
function copyGuide(target,manifest) {
  const source = path.join(root,'_site');
  const versionText = fs.readFileSync(path.join(source,'version.json'),'utf8');
  const script = fs.readFileSync(path.join(source,'guide-data.js'),'utf8');
  const match = /^window\.guideData=(\{[^\r\n]*\});\s*$/.exec(script);
  const data = JSON.parse(match?.[1] || 'null');
  if (JSON.parse(versionText).revision !== revision || data?.revision !== revision ||
      data.articles.some(a => !manifest.files['docs/' + a.source.split('/docs/').pop()])) {
    throw Error('Guide data does not match HEAD.');
  }
  function copy(name,tracked) {
    if (!safeName(name)) throw Error('Unexpected guide asset.');
    const bytes = fs.readFileSync(path.join(source,name));
    if (digest(bytes) !== manifest.files[tracked]) throw Error('Guide asset does not match HEAD.');
    fs.mkdirSync(path.dirname(path.join(target,name)),{recursive:true});
    fs.writeFileSync(path.join(target,name),bytes,{flag:'wx'});
  }
  for (const name of ['index.html','reader.css','reader.js','illustration.svg','mark.svg']) copy(name,'guide/' + name);
  for (const image of data.images) {
    if (!/^screens\/[a-z0-9-]+\.png$/.test(image.src)) throw Error('Unexpected image.');
    copy(image.src,'evidence/' + image.src);
  }
  fs.writeFileSync(path.join(target,'version.json'),versionText);
  fs.writeFileSync(path.join(target,'guide-data.js'),'window.guideData=' + JSON.stringify(data) + ';\n');
}
async function main() {
  checkInputs();
  const npm = process.platform === 'win32' ? path.join(process.env.SystemRoot,'System32','cmd.exe') : 'npm';
  const args = ['ci','--ignore-scripts','--no-audit','--no-fund'];
  execFileSync(npm,process.platform === 'win32' ? ['/d','/c','npm.cmd',...args] : args,
    {cwd:__dirname, windowsHide:true, stdio:'inherit'});
  const {build, Platform, Arch} = require('electron-builder');
  const stage = fs.mkdtempSync(path.join(os.tmpdir(),'material-pack-'));
  try {
    const payload = archive(stage);
    const source = file => Buffer.from(payload.contents['companions/runtime/'+file],'base64');
    const project = Buffer.from(payload.contents['src/MaterialSettings/MaterialSettings.csproj'],'base64');
    const version = /<Version>(\d+\.\d+\.\d+)<\/Version>/.exec(project.toString())[1];
    const products = ['Guide','Builder'];
    for (const product of products) {
      checkInputs();
      const id = product.toLowerCase();
      const app = path.join(stage, id);
      const result = path.join(stage,id + '-output');
      fs.mkdirSync(app);
      saveJson(path.join(app,'package.json'), {
        name:'material-settings-' + id, version, main:'main.cjs', author:'Ding Ding Projects',
        description:'Material Settings ' + product, productName:'Material Settings ' + product
      });
      saveJson(path.join(app,'edition.json'),{product,version,revision,updated});
      fs.writeFileSync(path.join(app,'main.cjs'),source('main.cjs'));
      if (id === 'guide') copyGuide(app,payload.manifest);
      else {
        for (const file of ['source.cjs','jobs.cjs','preload.cjs','index.html','builder.css','builder.js']) {
          fs.writeFileSync(path.join(app,file),source(file));
        }
        fs.writeFileSync(path.join(app,'source.json.gz'),gzipSync(JSON.stringify(payload)));
        fs.writeFileSync(path.join(app,'mark.svg'),Buffer.from(payload.contents['guide/mark.svg'],'base64'));
      }
      await build({
        projectDir:app, targets:Platform.WINDOWS.createTarget(['portable'],Arch.x64), publish:'never',
        config:{
          appId:'org.dingdingprojects.materialsettings.' + id,
          electronVersion:require('./package.json').devDependencies.electron,
          directories:{output:result}, asar:true, npmRebuild:false,
          artifactName:'MaterialSettings-' + product + '.exe',
          win:{icon:path.join(root,'artifacts','Settings.ico'), signExecutable:false},
          portable:{requestExecutionLevel:'user'}
        }
      });
    }
    checkInputs();
    fs.mkdirSync(output,{recursive:true});
    for (const product of products) {
      const name = 'MaterialSettings-' + product + '.exe';
      const file = path.join(stage,product.toLowerCase() + '-output',name);
      if (!fs.statSync(file).size) throw Error('Empty package ' + name);
      fs.copyFileSync(file,path.join(output,name));
      console.log(name,revision,digest(fs.readFileSync(file)));
    }
  } finally {
    if (path.dirname(stage) === path.resolve(os.tmpdir()) && path.basename(stage).startsWith('material-pack-')) {
      fs.rmSync(stage,{recursive:true,force:true,maxRetries:3});
    }
  }
}
main().catch(error => { console.error(error.message); process.exitCode = 1; });
