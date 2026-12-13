'use strict';
const {app, BrowserWindow, dialog, session, shell} = require('electron');
const path = require('node:path');
const {pathToFileURL} = require('node:url');
const edition = require('./edition.json');
const builder = edition.product === 'Builder';
const index = path.join(__dirname,'index.html');
const home = pathToFileURL(index).href;
const localPage = url => url.split('#')[0] === home;

async function openProject(url, win) {
  const target = new URL(url);
  if (target.origin !== 'https://github.com' || target.username || target.password ||
      !/^\/Ding-Ding-Projects\/MaterialSettings(?:\/|$)/.test(target.pathname)) return;
  const result = await dialog.showMessageBox(win,{
    type:'question',message:'Open this project link in your browser?\n用瀏覽器開啟呢個專案連結？',
    detail:target.href,buttons:['Cancel / 取消','Open / 開啟'],defaultId:0,cancelId:0
  });
  if (result.response === 1) await shell.openExternal(target.href);
}
async function start() {
  session.defaultSession.setPermissionRequestHandler((_contents,_permission,done) => done(false));
  session.defaultSession.setPermissionCheckHandler(() => false);
  session.defaultSession.on('will-download',event => event.preventDefault());
  session.defaultSession.webRequest.onBeforeRequest({urls:['http://*/*','https://*/*']},
    (_details,done) => done({cancel:true}));
  const win = new BrowserWindow({
    title:'Material Settings ' + edition.product, width:builder ? 1040 : 1320, height:840,
    minWidth:360,minHeight:420,backgroundColor:'#f7f9f6',show:false,autoHideMenuBar:true,
    webPreferences:{
      sandbox:true, nodeIntegration:false, contextIsolation:true, webSecurity:true,
      devTools:false, webviewTag:false, navigateOnDragDrop:false,
      ...(builder ? {preload:path.join(__dirname,'preload.cjs')} : {})
    }
  });
  win.removeMenu();
  win.webContents.setWindowOpenHandler(() => ({action:'deny'}));
  win.webContents.on('will-navigate',(event,url) => {
    if (localPage(url)) return;
    event.preventDefault();
    if (!builder && url.startsWith('https://')) openProject(url,win).catch(() => {});
  });
  win.webContents.on('will-attach-webview',event => event.preventDefault());
  if (builder) require('./jobs.cjs').connect(win,edition,localPage);
  win.once('ready-to-show',() => win.show());
  await win.loadFile(index);
}
if (process.argv.includes('--revision')) {
  process.stdout.write(edition.revision + '\n');
  app.quit();
} else if (!app.requestSingleInstanceLock()) app.quit();
else {
  app.on('second-instance',() => {
    const win = BrowserWindow.getAllWindows()[0];
    if (win?.isMinimized()) win.restore();
    win?.focus();
  });
  app.on('window-all-closed',() => app.quit());
  app.whenReady().then(start).catch(() => {
    dialog.showErrorBox('Material Settings','Unable to open the packaged files.\n未能開啟隨附檔案。');
    app.exit(1);
  });
}
