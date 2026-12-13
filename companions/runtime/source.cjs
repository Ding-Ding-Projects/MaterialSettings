'use strict';
const fs = require('node:fs');
const path = require('node:path');
const {createHash} = require('node:crypto');
const {gunzipSync} = require('node:zlib');
const {execFileSync} = require('node:child_process');
const digest = bytes => createHash('sha256').update(bytes).digest('hex');

function safeName(name) {
  return typeof name === 'string' && !/[\\:\x00-\x1f<>"|?*]/.test(name) &&
    !/(^|\/)(\.agent|\.git|\.github|\.githooks|\.env[^/]*|node_modules|BUILDER\.md|source-manifest\.json|PERSONAL_VOCABULARY\.json|id_rsa|id_ed25519|credentials(?:\.json)?|\.npmrc|\.ssh)(\/|$)/i.test(name) &&
    !/\.(pfx|p12|snk|key|pem|user|suo|local\.json|log)$/i.test(name) &&
    name.split('/').every(part => part && !/[. ]$/.test(part) &&
      !/^(con|prn|aux|nul|com[0-9]|lpt[0-9])(\.|$)/i.test(part));
}
function plain(file, dir) {
  const info = fs.lstatSync(file);
  if (info.isSymbolicLink() || !(dir ? info.isDirectory() : info.isFile())) throw Error('Invalid source type.');
}
function unpack(userData, revision) {
  const payload = JSON.parse(gunzipSync(fs.readFileSync(path.join(__dirname,'source.json.gz'))));
  const {manifest,contents} = payload;
  if (manifest.revision !== revision || !/^[a-f0-9]{40}$/.test(revision) ||
      Object.keys(manifest.files).length !== Object.keys(contents).length) throw Error('Invalid source manifest.');
  for (const [name,sha] of Object.entries(manifest.files)) {
    if (!safeName(name) || !Object.hasOwn(contents,name) ||
        digest(Buffer.from(contents[name],'base64')) !== sha) throw Error('Invalid archived input.');
  }
  const parent = path.join(userData,'Sources');
  fs.mkdirSync(parent,{recursive:true});
  plain(parent,true);
  const dest = path.join(parent,revision);
  if (!fs.existsSync(dest)) {
    const temp = fs.mkdtempSync(path.join(parent,'unpack-'));
    for (const [name,base64] of Object.entries(contents)) {
      const file = path.join(temp,name);
      fs.mkdirSync(path.dirname(file),{recursive:true});
      fs.writeFileSync(file,Buffer.from(base64,'base64'),{flag:'wx'});
    }
    fs.writeFileSync(path.join(temp,'source-manifest.json'),JSON.stringify(manifest),{flag:'wx'});
    fs.renameSync(temp,dest);
  }
  return {dest,manifest};
}
function verify(folder, manifest, external) {
  if (!path.isAbsolute(folder) || /^\\\\/.test(folder) || /[%!&|<>^"]/.test(folder)) throw Error('Unsupported path.');
  plain(folder,true);
  const expected = new Set(Object.keys(manifest.files));
  const outputs = /^(?:artifacts|packages|tools\/\.cache|companions\/node_modules|_site|(?:src|tests|tools)\/[^/]+\/(?:bin|obj))$/i;
  const visit = (dir = '') => {
    for (const item of fs.readdirSync(path.join(folder,dir),{withFileTypes:true})) {
      const name = dir ? dir + '/' + item.name : item.name;
      if (item.isSymbolicLink()) throw Error('Unexpected link.');
      if (external && ['.git','.githooks','.github','.agent','BUILDER.md','.vs'].includes(name)) continue;
      if (!external && name === 'source-manifest.json') continue;
      if (item.isDirectory()) {
        if (!outputs.test(name)) visit(name);
        continue;
      }
      if (!item.isFile() || !expected.delete(name)) throw Error('Unexpected source file.');
      const bytes = fs.readFileSync(path.join(folder,name));
      if (digest(bytes) !== manifest.files[name] &&
          !(external && !bytes.includes(0) &&
            digest(bytes.toString().replaceAll('\r\n','\n')) === manifest.files[name])) throw Error('Source changed.');
    }
  };
  visit();
  if (expected.size) throw Error('Incomplete source.');
  if (external) {
    const git = (...args) => execFileSync('git.exe',['-C',folder,...args],{
      encoding:'utf8',timeout:8000,windowsHide:true,stdio:['ignore','pipe','ignore']
    }).trim();
    if (git('rev-parse','HEAD') !== manifest.revision ||
        fs.realpathSync(git('rev-parse','--show-toplevel')) !== fs.realpathSync(folder) ||
        !/^(?:https:\/\/github\.com\/|git@github\.com:)Ding-Ding-Projects\/MaterialSettings(?:\.git)?$/i.test(
          git('config','--local','--get','remote.origin.url'))) throw Error('Unexpected checkout.');
  } else {
    const file = path.join(folder,'source-manifest.json');
    plain(file,false);
    if (fs.readFileSync(file,'utf8') !== JSON.stringify(manifest)) throw Error('Manifest changed.');
  }
}
module.exports = {digest,safeName,unpack,verify};
