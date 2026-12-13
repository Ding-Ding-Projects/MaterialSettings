'use strict';
const {app,dialog,ipcMain} = require('electron');
const path = require('node:path');
const fs = require('node:fs');
const {spawn,execFileSync} = require('node:child_process');
const {unpack,verify,digest} = require('./source.cjs');
const commands = Object.freeze({
  build:'build.bat',
  run:'build.bat --run',
  installer:'build-installer.bat --package-only',
  publish:'build-installer.bat'
});
function connect(win, edition, localPage) {
  const state = {edition,folder:'',external:false,notice:'',active:null,waiting:[],history:[],paused:false};
  let snapshot, decision = false, sequence = 0, child;
  const system = path.join(process.env.SystemRoot,'System32');
  const changed = () => {
    if (!win.isDestroyed() && !win.webContents.isLoadingMainFrame()) win.webContents.send('build:changed');
  };
  function select(folder) {
    if (!snapshot) snapshot = unpack(app.getPath('userData'),edition.revision);
    verify(folder || snapshot.dest,snapshot.manifest,Boolean(folder));
    state.folder = folder || snapshot.dest;
    state.external = Boolean(folder);
    state.notice = '';
  }
  try { select(); } catch { state.notice = 'sourceError'; }
  const handle = (name,fn) => ipcMain.handle('build:' + name, async (event,value) => {
    if (event.sender !== win.webContents || event.senderFrame !== win.webContents.mainFrame ||
        !localPage(event.senderFrame.url)) throw Error('Unexpected sender.');
    if (name === 'status') return state;
    if (decision) return;
    decision = true;
    try { await fn(value); }
    catch { state.notice = 'sourceError'; }
    finally { decision = false; changed(); }
  });
  const busy = () => Boolean(state.active || state.waiting.length);
  handle('status');
  handle('choose',async () => {
    if (busy()) return;
    const result = await dialog.showOpenDialog(win,{properties:['openDirectory'],title:'Material Settings'});
    if (!result.canceled) select(result.filePaths[0]);
  });
  handle('bundled',() => { if (!busy()) select(); });

  function finish(job,result,exitCode) {
    if (state.active !== job) return;
    child = null;
    state.active = null;
    state.history.unshift({...job,result,exitCode,ended:Date.now()});
    state.history.length = Math.min(12,state.history.length);
    state.paused = result !== 'complete' && state.waiting.length > 0;
    changed();
    if (!state.paused) next();
  }
  function next() {
    if (state.paused || state.active || !state.waiting.length) return;
    const job = state.active = state.waiting.shift();
    job.started = Date.now();
    job.phase = 'checking';
    changed();
    setImmediate(() => {
      if (job !== state.active) return;
      try {
        verify(state.folder,snapshot.manifest,state.external);
        if (job.action === 'publish') {
          if (!state.external || !job.confirmed) throw Error();
          execFileSync('gh.exe',['auth','status','--hostname','github.com'],{
            timeout:15000,windowsHide:true,stdio:'ignore'
          });
        }
      } catch { finish(job,job.action === 'publish' ? 'authError' : 'sourceError',null); return; }
      job.phase = 'preparing';
      changed();
      // The shell receives a constant command. The selected path is only its working directory.
      try {
        child = spawn(path.join(system,'cmd.exe'),['/d','/c',commands[job.action]],{
          cwd:state.folder,windowsHide:true,stdio:['ignore','pipe','pipe']
        });
      } catch { finish(job,'launchError',null); return; }
      const inspect = chunk => {
        if (job !== state.active || job.phase === 'stopping') return;
        const text = String(chunk);
        const phase = /Restoring packages|Determining projects to restore/i.test(text) ? 'restore' :
          /MaterialSettings .*->|Build succeeded|MaterialSettings\.dll/i.test(text) ? 'compiling' :
          /Squirrel|Creating package/i.test(text) ? 'packaging' : null;
        if (phase && phase !== job.phase) { job.phase = phase; changed(); }
      };
      child.stdout.on('data',inspect);
      child.stderr.on('data',inspect);
      child.once('error',() => finish(job,'launchError',null));
      child.once('close',code => {
        if (job.phase === 'stopping') return finish(job,'cancelled',code);
        if (code !== 0) return finish(job,'failed',code);
        if (['build','run'].includes(job.action)) {
          try {
            const receipt = JSON.parse(fs.readFileSync(path.join(state.folder,'artifacts','build.json'),'utf8').replace(/^\uFEFF/,''));
            if (receipt.revision !== edition.revision || !(Date.parse(receipt.built) >= job.started - 1000)) throw Error();
          } catch { return finish(job,'noReceipt',code); }
        }
        if (['installer','publish'].includes(job.action)) {
          try {
            const folder = path.join(state.folder,'artifacts');
            const file = path.join(folder,'installer.json');
            const receipt = JSON.parse(fs.readFileSync(file,'utf8').replace(/^\uFEFF/,''));
            if (receipt.revision !== edition.revision || receipt.published !== (job.action === 'publish') ||
                fs.statSync(file).mtimeMs < job.started - 1000 ||
                !/^\d+\.\d+\.\d+(?:\.\d+)?$/.test(receipt.version)) throw Error();
            for (const name of ['Setup.exe','RELEASES','MaterialSettings-' + receipt.version + '-full.nupkg']) {
              const asset = receipt.assets.find(a => a.name === name);
              const bytes = fs.readFileSync(path.join(folder,'installer',name));
              if (!asset || bytes.length !== asset.size || digest(bytes) !== asset.sha256) throw Error();
            }
          } catch { return finish(job,'noReceipt',code); }
        }
        finish(job,'complete',code);
      });
    });
  }
  handle('enqueue',async action => {
    if (typeof action !== 'string' || !Object.hasOwn(commands,action) || !state.folder) return;
    if (state.waiting.length >= 8) { state.notice = 'full'; return; }
    if (action === 'publish') {
      if (!state.external) return;
      const result = await dialog.showMessageBox(win,{
        type:'warning',defaultId:0,cancelId:0,buttons:['Cancel / 取消','Publish / 發佈'],
        message:'Build the installer and publish a GitHub release?\n要建立安裝程式同發佈 GitHub 版本？',
        detail:'Ding-Ding-Projects/MaterialSettings\n' + edition.revision + '\n' + state.folder +
          '\nUses your signed-in GitHub CLI account. This action can run later in the queue.\n會用你已登入嘅 GitHub CLI 帳戶。呢項工作可能稍後先執行。'
      });
      if (result.response !== 1) return;
    }
    state.notice = '';
    state.waiting.push({id:++sequence,action,command:commands[action],confirmed:action === 'publish'});
    next();
  });
  handle('cancel',id => {
    if (!Number.isSafeInteger(id)) return;
    const index = state.waiting.findIndex(job => job.id === id);
    if (index >= 0) {
      state.waiting.splice(index,1);
      if (!state.waiting.length) state.paused = false;
      return;
    }
    const job = state.active;
    if (job?.id !== id) return;
    if (job.phase === 'checking') return finish(job,'cancelled',null);
    // Never interrupt a setup prompt, release, installer or newly launched desktop application.
    if (job.action !== 'build' || !['restore','compiling'].includes(job.phase) ||
        !child?.pid || child.exitCode !== null) { state.notice = 'cannotStop'; return; }
    const previous = job.phase;
    job.phase = 'stopping';
    changed();
    try {
      execFileSync(path.join(system,'taskkill.exe'),['/PID',String(child.pid),'/T','/F'],{
        windowsHide:true,timeout:5000,stdio:'ignore'
      });
    } catch { job.phase = previous; state.notice = 'cannotStop'; }
  });
  handle('resume',() => { state.paused = false; next(); });
  win.on('close',event => {
    if (busy() || decision) {
      event.preventDefault();
      state.notice = 'busy';
      changed();
    }
  });
}
module.exports = {connect};
