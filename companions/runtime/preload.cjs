'use strict';
const {contextBridge,ipcRenderer} = require('electron');
contextBridge.exposeInMainWorld('workspace',Object.freeze({
  status:() => ipcRenderer.invoke('build:status'),
  choose:() => ipcRenderer.invoke('build:choose'),
  bundled:() => ipcRenderer.invoke('build:bundled'),
  enqueue:action => ipcRenderer.invoke('build:enqueue',action),
  cancel:id => ipcRenderer.invoke('build:cancel',id),
  resume:() => ipcRenderer.invoke('build:resume'),
  subscribe:callback => { ipcRenderer.on('build:changed',() => callback()); }
}));
