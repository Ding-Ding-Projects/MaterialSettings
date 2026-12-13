// Pattern searches use a separate, time-limited worker on supported origins.
(() => {
  'use strict';
  if (typeof document === 'undefined') {
    self.onmessage = ({data: {pattern, flags, rows}}) => {
      const expression = new RegExp(pattern, flags);
      self.postMessage(rows.map(text => expression.test(text)));
    };
    return;
  }

  const script = document.currentScript.src;
  const {version, updated, revision, categories, pages, articles, images} = window.guideData;
  const repo = 'https://github.com/Ding-Ding-Projects/MaterialSettings';
  const $ = selector => document.querySelector(selector);
  const escape = value => String(value ?? '').replace(/[&<>"']/g, c => ({
    '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;'
  })[c]);
  const key = 'material-settings.guide.v1';
  let local = true;
  let stored;
  try { stored = JSON.parse(localStorage.getItem(key)); } catch { local = false; }
  const prefs = {
    language: ['en','hk','both'].includes(stored?.language) ? stored.language : 'en',
    theme: ['light','dark'].includes(stored?.theme) ? stored.theme : 'auto',
    still: stored?.still === true,
    checked: new Set(Array.isArray(stored?.checked) ? stored.checked : [])
  };
  const t = (en, hk) => prefs.language === 'en' || !hk || hk === en ? en :
    prefs.language === 'hk' ? hk : en + ' / ' + hk;
  const label = item => t(item.title, item.cantonese);
  const task = page => t(page.task, page.taskCantonese);
  const find = (list, id) => list.find(item => item.id === id);
  const members = id => pages.filter(page => page.categoryId === id);
  const stepId = (page, index) => page.id + '.' + index;
  const count = page => [0,1,2].filter(index => prefs.checked.has(stepId(page, index))).length;
  const path = (kind, item) => '#' + kind + '/' + encodeURIComponent(item.id);
  const icons = {
    system:'M3 4h18v13H3zM12 17v3M8 20h8',
    devices:'M6 6l12 11-6 5V2l6 5L6 18',
    network:'M2 8q10-9 20 0M5 12q7-7 14 0M8 16q4-4 8 0M12 20h.1',
    personalization:'M9 13L19 3q3-1 2 2L11 16M10 16q0 5-8 5c3-2 0-7 6-7z',
    apps:'M3 3h7v7H3zM14 3h7v7h-7zM3 14h7v7H3zM14 14h7v7h-7z',
    accounts:'M8 7a4 4 0 1 0 8 0 4 4 0 1 0-8 0M4 21v-2a8 6 0 0 1 16 0v2z',
    time:'M3 12a9 9 0 1 0 18 0 9 9 0 1 0-18 0M12 6v6l4 2',
    gaming:'M7 6h10q3 0 4 5l1 6q0 5-6-1H8q-6 6-6 1l1-6q1-5 4-5M6 11h4M8 9v4M15 12h.2M18 10h.2',
    accessibility:'M10 4a2 2 0 1 0 4 0 2 2 0 1 0-4 0M3 8l9 2 9-2M12 10v5l-5 7M12 15l5 7',
    privacy:'M12 2l8 3v6q0 7-8 11-8-4-8-11V5zM9 12l2 2 4-5',
    update:'M20 11a8 8 0 0 0-14-5L3 9m0-5v5h5M4 13a8 8 0 0 0 14 5l3-3m0 5v-5h-5',
    home:'M3 10l9-8 9 8v11h-6v-8H9v8H3z',
    articles:'M12 6Q9 3 2 4v15q7-1 10 2 3-3 10-2V4q-7-1-10 2v15',
    canvas:'M3 4h18v16H3zM3 17l6-6 4 4 3-3 5 5M16 8h.1',
    progress:'M3 12a9 9 0 1 0 18 0 9 9 0 1 0-18 0M8 12l3 3 6-7',
    menu:'M3 5h18M3 12h18M3 19h18',
    search:'M3 10a7 7 0 1 0 14 0 7 7 0 1 0-14 0M15 15l6 6',
    next:'M9 5l7 7-7 7',
    download:'M12 3v12m-5-5 5 5 5-5M4 16v5h16v-5',
    sound:'M3 9h4l5-5v16l-5-5H3zM16 8q4 4 0 8M19 5q6 7 0 14',
    nightlight:'M20 15A9 9 0 0 1 9 3a9 9 0 1 0 11 12z',
    preferences:'M3 6h9m4 0h5M3 12h3m4 0h11M3 18h7m4 0h7M12 4h4v4h-4zM6 10h4v4H6zM10 16h4v4h-4z'
  };
  const icon = name => '<svg aria-hidden="true" width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.85" stroke-linecap="round" stroke-linejoin="round"><path d="' + icons[name] + '"/></svg>';
  const intros = {
    system:['Choose a screen, adjust sound or inspect this PC.','揀螢幕、調校音效或者查看電腦資料。'],
    devices:['Connect accessories and review how they respond.','連接配件，再檢查裝置嘅反應。'],
    network:['Start with your connection, then inspect its properties.','先睇連線狀態，再查網絡內容。'],
    personalization:['Give the desktop, taskbar and Start menu a familiar look.','自訂桌面、工作列同開始功能表。'],
    apps:['Manage installed software and what opens each file.','管理已安裝嘅程式同檔案開啟方式。'],
    accounts:['Review sign-in options and who can use this PC.','查看登入選項同邊個可以用呢部電腦。'],
    time:['Set the clock, region and languages you type in.','設定時鐘、地區同輸入語言。'],
    gaming:['Review play, recording and performance options.','檢查遊戲、錄製同效能選項。'],
    accessibility:['Find tools for seeing, hearing and interacting with the PC.','搵適合視覺、聽覺同操作需要嘅工具。'],
    privacy:['Check permissions before sharing device access.','分享裝置存取權之前先檢查權限。'],
    update:['Review update history and plan a suitable restart time.','查看更新記錄，再安排合適嘅重新啟動時間。']
  };
  const storageMessage = () => local ? t('Progress stays in this browser.','進度會留喺呢個瀏覽器。') :
    t('Storage is unavailable. Changes last until you reload.','未能儲存。重新載入後會失去今次嘅改動。');
  function save() {
    try {
      localStorage.setItem(key, JSON.stringify({...prefs, checked: [...prefs.checked]}));
      local = true;
    } catch { local = false; }
    document.querySelectorAll('.storage').forEach(el => el.textContent = storageMessage());
  }
  function apply() {
    document.documentElement.lang = prefs.language === 'hk' ? 'zh-HK' : 'en';
    document.documentElement.dataset.theme = prefs.theme;
    document.documentElement.classList.toggle('still', prefs.still);
  }

  const navLinks = [
    ['home','Field guide','使用指南'], ['progress','My progress','閱讀進度'],
    ['articles','Articles & wiki','文章同百科'], ['canvas','Canvas','設計畫布']
  ];
  const navItem = (href, name, symbol, extra = '') =>
    '<a href="' + href + '">' + icon(symbol) + '<span>' + escape(name) + '</span>' + extra + '</a>';
  function navigation() {
    return navLinks.map(([id,en,hk]) => navItem('#' + id,t(en,hk),id)).join('') +
      '<h2>' + t('Settings categories','設定分類') + '</h2>' +
      categories.map(c => navItem(path('category', c),label(c),c.id,'<small>' + members(c.id).length + '</small>')).join('');
  }
  function row(href, name, detail, symbol, status = '') {
    return '<a class="row" href="' + href + '"><span class="symbol">' + icon(symbol) +
      '</span><span><strong>' + escape(name) + '</strong><small>' + escape(detail) +
      '</small></span>' + (status ? '<small>' + status + '</small>' : '') + icon('next') + '</a>';
  }
  const pageRow = p => row(path('task', p),task(p),label(p),icons[p.id] ? p.id : p.categoryId,
    count(p) ? count(p) + '/3' : '');
  const articleRow = a => row(path('article', a),a.title,a.category,'articles');
  const group = html => '<div class="rows">' + html + '</div>';
  const homeLink = () => '<a href="#home">' + t('Field guide','使用指南') + '</a>';
  const heading = (title, text, trail = homeLink()) =>
    '<div class="trail">' + trail + '</div><h1>' + escape(title) + '</h1><p class="intro">' + escape(text) + '</p>';
  function demo() {
    return `<section class="demo">
      <div><h2>${t('Try the volume slider','試用音量滑桿')}</h2>
      <p>${t('This example changes only the illustration. In Material Settings, move the Output volume slider, review the proposed value and choose Apply.','呢個示範只會改變插圖。喺 Material Settings 入面，移動輸出音量滑桿，核對建議數值之後再揀套用。')}</p>
      <a href="#task/sound">${t('Read the sound guide','睇音效指南')}</a></div>
      <div><label for="volume">${icon('sound')}${t('Example volume','示範音量')} <output for="volume">40%</output></label>
      <input type="range" min="0" max="100" id="volume" value="40"></div>
    </section>`;
  }
  function home() {
    const featured = ['display','sound','network-wifi','bluetooth','nightlight','privacy-webcam']
      .map(id => find(pages,id)).filter(Boolean);
    return `<section class="cover"><div>
      <h1>${t('Settings field guide','設定使用指南')}</h1>
      <p>${t('Find the right Windows 11 setting and follow the steps in Material Settings.','搵出啱用嘅 Windows 11 設定，跟住步驟喺 Material Settings 操作。')}</p>
      <a class="primary" href="#task/display">${t('Start with your display','由顯示器開始')}${icon('next')}</a>
      </div><img src="illustration.svg" alt="" width="540" height="320"></section>
      <div class="section-title"><h2>${t('Everyday tasks','日常操作')}</h2>
        <a href="#categories">${t('All categories','所有分類')}</a></div>
      <div class="featured">${featured.map(pageRow).join('')}</div>
      ${demo()}
      <h2>${t('Downloads for Windows','Windows 下載')}</h2>
      <p>${t('The executables are unsigned. Check the hashes on the release page before opening a download.','執行檔未有簽署，開啟之前請先喺發佈頁核對雜湊值。')}</p>
      ${group(row(repo+'/releases/latest/download/MaterialSettings.exe',t('Portable desktop','便攜桌面版'),t('Self-contained x64 executable','獨立執行嘅 x64 檔案'),'download') +
        row(repo+'/releases/latest/download/MaterialSettings-Guide.pdf',t('Phone edition','手機版'),t('Open the full PDF with a linked index.','開啟有連結目錄嘅完整 PDF。'),'articles') +
        row(repo+'/releases/latest',t('Release files and checksums','發佈檔案同校驗碼'),t('Installer, offline Guide, Builder and SHA-256 list.','安裝程式、離線指南、建置工具同 SHA-256 清單。'),'download'))}
      <h2>${t('Explore the guide','探索指南')}</h2>
      ${group(row('#categories',t('All categories','所有分類'),t(pages.length + ' tasks in ' + categories.length + ' categories',categories.length + ' 個分類，共 ' + pages.length + ' 個操作'),'apps') +
        row('#articles',t('Articles & wiki','文章同百科'),t('Read the project documentation.','閱讀專案文件。'),'articles') +
        row('#canvas',t('Canvas','設計畫布'),t('Explore the design and reference images.','探索設計同參考圖片。'),'canvas'))}`;
  }
  const categoryIndex = () => heading(t('All categories','所有分類'),t('Choose a category to see its tasks.','揀一個分類睇相關操作。')) +
    group(categories.map(c => row(path('category',c), label(c),t(...intros[c.id]), c.id)).join(''));
  function category(c) {
    const list = members(c.id);
    return heading(label(c),t(...intros[c.id])) +
      list.filter(p => !p.parentId || !find(list,p.parentId)).map(p =>
        group(pageRow(p) + list.filter(q => q.parentId === p.id).map(pageRow).join(''))).join('') +
      list.filter(p => find(list,p.parentId)?.parentId).map(pageRow).join('');
  }
  function walkthrough(page) {
    const c = find(categories,page.categoryId);
    const parent = find(pages,page.parentId);
    const trail = homeLink() + icon('next') + '<a href="' + path('category',c) + '">' + escape(label(c)) + '</a>' +
      (parent ? icon('next') + '<a href="' + path('task',parent) + '">' + escape(label(parent)) + '</a>' : '');
    const steps = [
      t('In Material Settings, press Ctrl+K and search for “' + page.title + '”.',
        '喺 Material Settings 撳 Ctrl+K，再搜尋「' + page.cantonese + '」。'),
      page.workflow === 'Edit' ?
        t('Review the controls and readings on this page. For a Windows-managed action, choose the external arrow.',
          '查看本頁嘅控制項同讀數。要用 Windows 管理嘅選項，請揀外部箭嘴。') :
        page.workflow === 'Inspect' ?
        t('Review the local readings or preview first. To make a system-wide change, choose the external arrow.',
          '先查看本機資料或預覽。要更改系統設定，請揀外部箭嘴。') :
        t('Choose the external arrow to continue in Windows Settings. Some links open the parent page.','揀外部箭嘴去 Windows 設定繼續。部分連結會開啟上一層嘅設定。'),
      t(page.steps,page.stepsCantonese)
    ];
    const related = members(c.id).filter(p => p !== page);
    const next = [...new Set([parent, ...related.filter(p => p.parentId === page.id),
      ...related.filter(p => p.parentId === page.parentId), ...related].filter(Boolean))].slice(0,3);
    return heading(task(page),t(page.summary,page.summaryCantonese),trail) +
      `<section class="checklist"><div class="section-title"><h2>${escape(label(page))}</h2>
      <span id="counter" role="status">${count(page)}/3</span></div>
      <progress max="3" value="${count(page)}" aria-labelledby="counter"></progress>
      ${steps.map((step,i) => `<label><input type="checkbox" data-step="${i}" ${prefs.checked.has(stepId(page,i))?'checked':''}><span>${escape(step)}</span></label>`).join('')}
      <p><span class="storage">${storageMessage()}</span> ${t('Checking a step does not change your PC.','剔選步驟唔會更改電腦設定。')}</p></section>
      <aside class="note"><strong>${t('Keep in mind','提提你')}</strong><p>${escape(t(page.caveat,page.caveatCantonese))}</p>
      <small>${t('Windows destination','Windows 目的地')} <code>ms-settings:${escape(page.route || page.id)}</code></small></aside>
      ${page.id === 'sound' ? demo() : ''}
      <h2>${t('Related tasks','相關操作')}</h2>${group(next.map(pageRow).join(''))}`;
  }
  function progress() {
    const list = pages.filter(count);
    return heading(t('My progress','閱讀進度'),storageMessage()) +
      (list.length ? group(list.sort((a,b) => count(a)-count(b)).map(pageRow).join('')) :
        '<p>' + t('Check a step in any guide to see it here.','喺指南剔選一個步驟，就會喺度見到進度。') + '</p>' + group(pageRow(find(pages,'display'))));
  }
  function library() {
    return heading(t('Articles & wiki','文章同百科'),t('Read the complete articles in their original language.','閱讀原文嘅完整內容。')) +
      [...new Set(articles.map(a => a.category))].map(section =>
        '<h2>' + escape(section) + '</h2>' + group(articles.filter(a => a.category === section).map(articleRow).join(''))).join('');
  }
  function article(a) {
    const more = articles.filter(b => b.category === a.category && b !== a).slice(0,3);
    const source = /^https:\/\//.test(a.source) ? a.source : repo + '/blob/' + revision + '/' + a.source;
    // Only the build's sanitized article body is supplied as markup.
    return '<div class="trail">' + homeLink() + icon('next') + '<a href="#articles">' + t('Articles & wiki','文章同百科') + '</a></div>' +
      '<article>' + (/<h1[ >]/i.test(a.html) ? '' : '<h1>' + escape(a.title) + '</h1>') + a.html +
      '</article><a href="' + escape(source) + '">' + t('View source','睇原始檔案') + '</a>' +
      (more.length ? '<h2>' + t('Related reading','延伸閱讀') + '</h2>' + group(more.map(articleRow).join('')) : '');
  }
  function canvas() {
    return heading(t('Canvas','設計畫布'),t('The desktop and guide share a three-slider mark, a green selection color and a landscape illustration. The desktop layout keeps categories on the left and setting details on the right.','桌面程式同指南都採用三條滑桿標誌、綠色選取狀態同山景插圖。桌面版左邊係分類，右邊係設定詳情。')) +
      '<a href="' + repo + '/tree/' + escape(revision) + '/design">' + t('Browse design sources','睇設計原檔') + '</a>' +
      (images.length ? '<h2>' + t('Running desktop screens','桌面程式實際畫面') + '</h2><p>' + t('These original images show a read-only build. The controls in each image are illustrations here.','以下原圖來自唯讀模式，圖中嘅控制項只供參考。') + '</p>' + images.map(im => `<figure><a href="${escape(im.src)}"><img loading="lazy" src="${escape(im.src)}" alt="${escape(im.alt)}"></a><figcaption>${escape(im.title)}</figcaption></figure>`).join('') :
        '<p>' + t('No reviewed board images are included in this edition.','呢個版本未有經審閱嘅畫板圖片。') + '</p>');
  }
  const index = [
    ...categories.map(item => ({item,kind:'category'})),
    ...pages.map(item => ({item,kind:'task'})),
    ...articles.map(item => ({item,kind:'article'}))
  ].map(({item,kind}) => {
    const c = find(categories,item.categoryId);
    const text = [item.title,item.cantonese,item.task,item.taskCantonese,item.keywords,
      c?.title,c?.cantonese,item.summary,item.summaryCantonese,item.steps,item.stepsCantonese,
      item.category,item.html?.replace(/<[^>]*>/g,' ')].filter(Boolean).join(' ');
    return {item,kind,text};
  });
  let worker, timer, delay;
  let active;
  function cancelSearch() {
    worker?.terminate();
    clearTimeout(timer);
    clearTimeout(delay);
  }
  function search() {
    cancelSearch();
    const regex = !$('#patterns').hidden;
    const input = regex ? $('#pattern') : $('#query');
    const query = regex ? input.value : input.value.trim();
    const status = $('#feedback');
    const output = $('#results');
    input.removeAttribute('aria-invalid');
    status.textContent = '';
    output.replaceChildren();
    $('#reading').hidden = Boolean(query);
    if (!query) return;
    const fail = reason => {
      input.setAttribute('aria-invalid','true');
      status.textContent = reason;
    };
    const render = matches => {
      const found = index.filter((_,i) => matches[i]);
      status.textContent = found.length ? t('Results','結果') + ' (' + found.length + ')' :
        t('No matches. Try a broader term such as sound.','搵唔到。試下搜尋「音效」之類嘅字眼。');
      output.innerHTML = group(found.map(({item,kind}) => kind === 'task' ? pageRow(item) :
        kind === 'article' ? articleRow(item) : row(path(kind,item),label(item),t(...intros[item.id]),item.id)).join(''));
    };
    if (!regex) {
      const words = query.toLowerCase().split(/\s+/);
      render(index.map(({text}) => words.every(word => text.toLowerCase().includes(word))));
      return;
    }
    const flags = 'u' + ($('#ignore').checked ? 'i' : '') + ($('#multiline').checked ? 'm' : '');
    try { new RegExp(query, flags); }
    catch { return fail(t('Invalid expression. Check the brackets and escapes.','格式有誤，請檢查括號同跳脫字元。')); }
    const rows = index.map(({text}) => text.slice(0,8192));
    function restricted() {
      cancelSearch();
      // No repetitions, lookarounds, groups or backreferences on the UI thread.
      if (/[\\(){}*+?]/.test(query)) {
        return fail(t('This browser cannot isolate this pattern. Use plain text, anchors, character classes or alternatives.','瀏覽器無法隔離執行呢個模式。請改用純文字、錨點、字元組或選項。'));
      }
      const safe = new RegExp(query,flags);
      render(rows.map(text => safe.test(text)));
    }
    status.textContent = t('Searching…','搜尋中…');
    delay = setTimeout(() => {
      try {
        worker = new Worker(script);
        worker.onerror = restricted;
        worker.onmessage = event => { cancelSearch(); render(event.data); };
        timer = setTimeout(() => {
          cancelSearch();
          fail(t('Time limit reached. Shorten your pattern.','搜尋超時，請縮短模式。'));
        }, 500);
        worker.postMessage({rows, flags, pattern:query});
      } catch { restricted(); }
    },140);
  }
  function fragments() {
    const options = [['^','Start','開頭'],['$','End','結尾'],['.','Any character','任何字元'],['|','Or','或者'],
      ['[0-9]','Digit','數字'],['[A-Za-z]','Letter','英文字母'],['[一-鿿]','Chinese','中文字'],['(?:)','Group','群組'],['+','One or more','一個或以上']];
    return options.map(([piece,en,hk]) => '<button data-insert="' + piece + '">' + t(en,hk) + ' <code>' + piece + '</code></button>').join('');
  }
  function shell() {
    apply();
    const name = t('Find a setting or article','搵設定或者文章');
    const preferences = t('Reading preferences','閱讀偏好');
    const menu = t('Contents','目錄');
    $('#root').innerHTML = `
      <header>
        <button class="square" id="menu" aria-label="${menu}">${icon('menu')}</button>
        <a class="brand" href="#home"><img src="mark.svg" width="38" height="38" alt="">Material Settings</a>
        <div class="finder" role="search">
          <label for="query">${icon('search')}</label>
          <input type="search" maxlength="160" id="query" aria-label="${name}" placeholder="${t('Search','搜尋')}" autocomplete="off">
          <kbd>Ctrl K</kbd>
          <button id="regex" aria-expanded="false" aria-controls="patterns" title="${t('Regex builder','正規表示式工具')}" aria-label="${t('Regex builder','正規表示式工具')}">.*</button>
        </div>
        <button class="square" id="prefs" title="${preferences}" aria-label="${preferences}">${icon('preferences')}</button>
        <a class="download" href="${repo}/releases/latest/download/Setup.exe" aria-label="${t('Download Windows installer','下載 Windows 安裝程式')}">${icon('download')}<span>${t('Download','下載')}</span></a>
      </header>
      <div class="layout">
        <nav aria-label="${menu}">${navigation()}</nav>
        <main tabindex="-1">
          <section id="patterns" hidden>
            <label for="pattern">${t('Regex builder','正規表示式工具')}</label>
            <input type="text" id="pattern" spellcheck="false" maxlength="128" placeholder="Wi-Fi|Bluetooth">
            <div class="pieces">${fragments()}</div>
            <div class="options">
              <label><input id="ignore" type="checkbox" checked>${t('Ignore case','忽略大小寫')}</label>
              <label><input id="multiline" type="checkbox">${t('Multiline','多行模式')}</label>
              <button id="plain">${t('Back to text search','返回文字搜尋')}</button>
            </div>
            <small>${t('Browser JavaScript with Unicode. Up to 128 characters, the first 8,192 per entry and 500 ms in a worker. Only simple patterns work without a worker.','瀏覽器 JavaScript，支援 Unicode。模式最多 128 個字元，每項搜尋首 8,192 個字元，獨立執行限時 500 毫秒。無法隔離執行時只支援簡單模式。')}</small>
          </section>
          <div id="feedback" role="status"></div><div id="results"></div>
          <div id="reading"></div>
          <footer>
            <span>Material Settings ${escape(version)}</span>
            <span>${t('Updated','更新')} ${escape(updated)}</span>
            <a href="${repo}/tree/${escape(revision)}">${t('Source','原始碼')} ${escape(revision?.slice(0,7))}</a>
          </footer>
        </main>
      </div>
      <dialog id="drawer" aria-label="${menu}"><form method="dialog"><button>${t('Close','關閉')}</button></form>
        <nav>${navigation()}</nav></dialog>
      <dialog id="settings" aria-labelledby="pTitle">
        <h2 id="pTitle">${preferences}</h2>
        <label>${t('Language','語言')}<select id="language">
          <option value="en">English</option><option value="hk">廣東話</option><option value="both">English + 廣東話</option>
        </select></label>
        <label>${t('Appearance','外觀')}<select id="theme"><option value="auto">${t('Follow device','跟裝置')}</option>
          <option value="light">${t('Light','淺色')}</option><option value="dark">${t('Dark','深色')}</option></select></label>
        <label><input type="checkbox" id="still">${t('Reduce motion','減少動畫')}</label>
        <p class="storage">${storageMessage()}</p>
        <form method="dialog"><button class="primary">${t('Done','完成')}</button></form>
      </dialog>`;
    $('#language').value = prefs.language;
    $('#theme').value = prefs.theme;
    $('#still').checked = prefs.still;
    $('#prefs').onclick = () => $('#settings').showModal();
    $('#menu').onclick = () => $('#drawer').showModal();
    $('#regex').onclick = $('#plain').onclick = () => {
      const open = $('#patterns').hidden;
      $('#patterns').hidden = !open;
      $('#regex').setAttribute('aria-expanded',String(open));
      if (open) $('#pattern').focus();
      else $('#query').focus();
      window.scrollTo(0,0);
      search();
    };
    $('#query').oninput = () => {
      $('#patterns').hidden = true;
      $('#regex').setAttribute('aria-expanded','false');
      window.scrollTo(0,0);
      search();
    };
    $('#pattern').oninput = $('#ignore').onchange = $('#multiline').onchange = search;
    $('.pieces').onclick = event => {
      const text = event.target.closest('button')?.dataset.insert;
      if (!text) return;
      const input = $('#pattern');
      if (input.value.length + text.length > input.maxLength) return;
      input.setRangeText(text,input.selectionStart,input.selectionEnd,'end');
      if (text === '(?:)') input.setSelectionRange(input.selectionEnd-1,input.selectionEnd-1);
      input.focus();
      search();
    };
    $('#theme').onchange = event => { prefs.theme = event.target.value; apply(); save(); };
    $('#still').onchange = event => { prefs.still = event.target.checked; apply(); save(); };
    $('#language').onchange = event => {
      prefs.language = event.target.value;
      save();
      const draft = ['query','pattern','ignore','multiline','patterns'].map(id => $('#' + id));
      shell();
      route(false);
      $('#query').value = draft[0].value;
      $('#pattern').value = draft[1].value;
      $('#ignore').checked = draft[2].checked;
      $('#multiline').checked = draft[3].checked;
      $('#patterns').hidden = draft[4].hidden;
      $('#regex').setAttribute('aria-expanded',String(!draft[4].hidden));
      search();
      $('#settings').showModal();
      $('#language').focus();
    };
  }
  function route(focus = true) {
    let hash;
    try { hash = decodeURIComponent(location.hash.slice(1)) || 'home'; }
    catch { hash = 'unknown'; }
    const slash = hash.indexOf('/');
    const kind = slash < 0 ? hash : hash.slice(0,slash);
    const id = slash < 0 ? null : hash.slice(slash+1);
    active = kind === 'task' && find(pages,id);
    const categoryItem = kind === 'category' && find(categories,id);
    const articleItem = kind === 'article' && find(articles,id);
    const destinations = new Map([['home',home],['articles',library],['categories',categoryIndex],['canvas',canvas],['progress',progress]]);
    const render = destinations.get(hash);
    $('#reading').innerHTML = active ? walkthrough(active) : categoryItem ? category(categoryItem) :
      articleItem ? article(articleItem) : render ? render() :
      heading(t('Guide not found','搵唔到指南'),t('Use search to find the current page.','請用搜尋搵返最新嘅頁面。'));
    const current = active ? '#category/' + active.categoryId : articleItem ? '#articles' : '#' + hash;
    document.querySelectorAll('nav a').forEach(a => {
      if (a.hash === current) a.setAttribute('aria-current',active || articleItem ? 'location' : 'page');
      else a.removeAttribute('aria-current');
    });
    document.title = $('#reading h1')?.textContent + ' | Material Settings';
    $('#drawer').close();
    $('#query').value = '';
    $('#patterns').hidden = true;
    $('#regex').setAttribute('aria-expanded','false');
    search();
    if ($('#volume')) $('#volume').oninput = event => $('output').textContent = event.target.value + '%';
    if (focus) {
      $('main').focus({preventScroll:true});
      window.scrollTo(0,0);
    }
  }
  document.addEventListener('change',event => {
    const i = event.target.dataset.step;
    if (!active || i == null) return;
    const id = stepId(active,i);
    if (event.target.checked) prefs.checked.add(id);
    else prefs.checked.delete(id);
    save();
    $('#counter').textContent = count(active) + '/3';
    $('progress').value = count(active);
  });
  document.addEventListener('click',event => {
    const link = event.target.closest('a[href^="#"]');
    if (link && !event.defaultPrevented && !event.ctrlKey && !event.metaKey && !event.shiftKey &&
        link.hash === (location.hash || '#home')) {
      event.preventDefault();
      route();
    }
  });
  document.addEventListener('keydown',event => {
    if ($('dialog[open]') || event.isComposing) return;
    const input = $('#patterns').hidden ? $('#query') : $('#pattern');
    if ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === 'k') {
      event.preventDefault();
      input.focus();
      input.select();
    }
    if (event.key === 'Escape' && (!$('#patterns').hidden || $('#query').value)) {
      event.preventDefault();
      if (!$('#patterns').hidden) $('#plain').click();
      else { input.value = ''; input.focus(); search(); }
    }
    const rows = [...document.querySelectorAll('#results a')];
    if (!rows.length) return;
    if (event.target === input && event.key === 'Enter') rows[0].click();
    const i = rows.indexOf(event.target);
    if (event.target !== input && i < 0) return;
    if (event.key === 'ArrowDown' || event.key === 'ArrowUp') {
      event.preventDefault();
      const next = event.key === 'ArrowDown' ? Math.min(i+1, rows.length-1) : i-1;
      (rows[next] || input).focus();
    }
  });
  window.addEventListener('hashchange', () => route());
  shell();
  route(false);
})();
