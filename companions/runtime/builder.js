'use strict';
const copy = {
  title:['Build workspace','建置工作區'],
  source:['Bundled source','隨附原始碼'],
  external:['Selected checkout','已選取嘅原始碼目錄'],
  unavailable:['No verified source','未有已驗證嘅原始碼'],
  browse:['Choose a matching folder','揀相同版本嘅資料夾'],
  bundled:['Use bundled source','使用隨附原始碼'],
  actions:['Build actions','建置選項'],
  build:['Build','建置'],
  run:['Build and run','建置並執行'],
  installer:['Build installer','建立安裝程式'],
  publish:['Build installer and publish','建立安裝程式並發佈'],
  explainBuild:['Prepare the .NET SDK and compile the Windows desktop app. Approve setup in Windows if prompted.','準備 .NET SDK 同編譯 Windows 桌面程式。如果 Windows 要求確認，請親自批准。'],
  explainRun:['Open the desktop app after the build succeeds.','建置成功後開啟桌面程式。'],
  explainPackage:['Create the installer locally in artifacts/installer. Publishing requires a matching project checkout.','喺 artifacts/installer 建立本機安裝程式。要發佈就要先揀相同版本嘅專案目錄。'],
  explainPublish:['Also publish to GitHub with the signed-in account. Confirmation required.','同時用已登入嘅帳戶發佈到 GitHub。需要再確認。'],
  queue:['Build queue','建置隊列'],
  queuePrefix:['Queue','排隊'],
  waiting:['Waiting','等候中'],
  after:['Runs after','排喺呢項工作之後'],
  recent:['Recent results','最近結果'],
  empty:['No builds this session.','今次未有建置記錄。'],
  idle:['Ready for a build.','已準備好建置。'],
  checking:['Checking source files','檢查原始檔案'],
  preparing:['Running the build script','執行建置指令檔'],
  restore:['Restoring packages','還原套件'],
  compiling:['Compiling the desktop app','編譯桌面程式'],
  packaging:['Packaging the installer','封裝安裝程式'],
  stopping:['Stopping the build','停止建置中'],
  paused:['Queue paused after an incomplete build. Check the last result before resuming.','上次建置未完成，隊列已暫停。繼續之前請查看結果。'],
  resume:['Run next','執行下一項'],
  cancel:['Cancel','取消'],
  complete:['Completed','已完成'],
  failed:['Build failed. Check setup and retry.','建置失敗。請檢查安裝狀態再試。'],
  cancelled:['Stopped before completion.','完成前已停止。'],
  sourceError:['Source verification failed. Choose an unchanged local checkout matching the revision below.','未能驗證原始碼。請揀未經修改、符合下列版本嘅本機專案目錄。'],
  authError:['Check the selected revision and GitHub CLI sign-in before publishing.','發佈前請檢查所選版本同 GitHub CLI 登入狀態。'],
  launchError:['Cannot start the build script. Check access to the folder.','未能執行建置指令檔。請檢查資料夾權限。'],
  noReceipt:['Missing or mismatched build output. Verify the source and retry.','建置結果遺失或不符。請核對原始碼再試。'],
  full:['The queue already has eight waiting jobs. Cancel one to add another.','已有八項工作等候中。要加入新工作，請先取消一項。'],
  cannotStop:['This phase cannot be interrupted safely. You can still cancel waiting jobs.','而家嘅步驟唔可以安全中斷。你仍然可以取消等候中嘅工作。'],
  busy:['Finish the current job and clear the queue before closing or changing folders.','請先完成目前工作同清空隊列，先至關閉或者更改資料夾。'],
  exit:['Exit code','結束代碼'],
  seconds:['seconds','秒']
};
const $ = id => document.getElementById(id);
const api = window.workspace;
let state;
try { $('language').value = localStorage.getItem('build.language') || 'en'; } catch {}
function t(key) {
  const [en,hk] = copy[key];
  return $('language').value === 'hk' ? hk : $('language').value === 'both' ? en + ' / ' + hk : en;
}
function add(parent,tag,text,style) {
  const item = document.createElement(tag);
  item.textContent = text;
  if (style) item.className = style;
  parent.append(item);
  return item;
}
function record(parent,job,position,previous) {
  const el = add(parent,'div','','record');
  add(el,'strong','#' + job.id + '  ' + t(job.action));
  add(el,'code',job.command);
  if (job.result) {
    add(el,'p',t(job.result),job.result === 'complete' ? '' : 'warning');
    const elapsed = ((job.ended-job.started)/1000).toFixed(1) + ' ' + t('seconds');
    add(el,'p',job.exitCode == null ? elapsed : t('exit') + ' ' + job.exitCode + ' · ' + elapsed);
    return;
  }
  if (position) add(el,'p',t('waiting') + ' ' + position + (previous ? ' · ' + t('after') + ' #' + previous.id : ''));
  if (position || job.phase === 'checking' || (job.action === 'build' && ['restore','compiling'].includes(job.phase))) {
    const cancel = add(el,'button',t('cancel') + ' #' + job.id);
    cancel.id = 'cancel-' + job.id;
    cancel.onclick = () => api.cancel(job.id);
  } else add(el,'p',t('cannotStop'));
}
function render() {
  const focus = document.activeElement.id;
  const {edition,folder,external,active,waiting,history,notice,paused} = state;
  const busy = Boolean(active || waiting.length);
  document.documentElement.lang = $('language').value === 'hk' ? 'zh-HK' : 'en';
  document.querySelectorAll('[data-label]').forEach(el => el.textContent = t(el.dataset.label));
  $('version').textContent = 'Material Settings ' + edition.version;
  $('sourceName').textContent = t(!folder ? 'unavailable' : external ? 'external' : 'source');
  $('folder').textContent = folder;
  $('revision').textContent = edition.revision;
  $('notice').textContent = notice ? t(notice) : '';
  $('browse').disabled = $('bundled').disabled = busy;
  $('bundled').hidden = Boolean(folder && !external);
  $('publishOption').hidden = !external;
  if (!external) $('publish').checked = false;
  for (const button of document.querySelectorAll('[data-action]')) {
    const action = button.dataset.action === 'installer' && $('publish').checked ? 'publish' : button.dataset.action;
    button.disabled = !folder;
    button.textContent = (busy ? t('queuePrefix') + ' · ' : '') + t(action);
    button.onclick = () => {
      $('publish').checked = false;
      api.enqueue(action);
    };
  }
  $('status').textContent = t(active ? active.phase : paused ? 'paused' : folder ? 'idle' : 'unavailable');
  document.querySelector('progress').hidden = !active;
  $('resume').hidden = !paused;
  $('jobs').replaceChildren();
  if (active) record($('jobs'),active);
  waiting.forEach((job,i) => record($('jobs'),job,i+1,waiting[i-1] || active));
  $('history').replaceChildren();
  if (!history.length) add($('history'),'p',t('empty'));
  history.forEach(job => record($('history'),job));
  if (focus.startsWith('cancel-')) ($(focus) || ($('resume').hidden ? $('language') : $('resume'))).focus();
}
async function refresh() { state = await api.status(); render(); }
$('browse').onclick = () => api.choose();
$('bundled').onclick = () => api.bundled();
$('resume').onclick = () => api.resume();
$('publish').onchange = render;
$('language').onchange = () => {
  try { localStorage.setItem('build.language',$('language').value); } catch {}
  render();
};
api.subscribe(refresh);
refresh();
