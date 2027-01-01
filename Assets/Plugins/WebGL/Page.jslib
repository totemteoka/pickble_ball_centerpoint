mergeInto(LibraryManager.library, {
  Page_State: function (lang, play) { if (window.pageState) window.pageState(UTF8ToString(lang), play); },
  Page_Inset: function (i) { return window.pageInset ? window.pageInset[i] : 0; },
  Page_Share: function (p, n, text) {
    var t = UTF8ToString(text), b = new Blob([HEAPU8.slice(p, p + n)], { type: 'image/png' }), f = new File([b], 'pickleball.png', { type: 'image/png' });
    var save = function () { var a = document.createElement('a'); a.href = URL.createObjectURL(b); a.download = 'pickleball.png'; a.click(); setTimeout(function () { URL.revokeObjectURL(a.href); }, 9000); };
    if (navigator.canShare && navigator.canShare({ files: [f] })) navigator.share({ files: [f], text: t }).catch(function (e) { if (e.name !== 'AbortError') save(); }); else save();
  },
  Page_Copy: function (text) { var t = UTF8ToString(text), ask = function () { window.prompt('', t); }; if (navigator.clipboard && window.isSecureContext) navigator.clipboard.writeText(t).catch(ask); else ask(); },
  Page_Ask: function (title) { var s = window.prompt(UTF8ToString(title), '') || '', n = lengthBytesUTF8(s) + 1, p = _malloc(n); stringToUTF8(s, p, n); return p; }
});
mergeInto(LibraryManager.library, {
  // đường nối tới máy chủ phòng đấu; tin đến xếp hàng chờ game lấy từng khung hình
  Net_Open: function (url) {
    var u = UTF8ToString(url), all = window.pkNet = window.pkNet || [], n = { s: 0, q: [] };
    // thử trong máy: chỉ khi trang cũng đang mở từ chính máy này
    if (/^(localhost|127\.0\.0\.1)$/.test(location.hostname)) u = new URLSearchParams(location.search).get('net') || u;
    try { n.w = new WebSocket(u); n.w.binaryType = 'arraybuffer'; } catch (e) { n.s = 2; return all.push(n) - 1; }
    n.w.onopen = function () { if (n.s === 0) n.s = 1; }; n.w.onclose = n.w.onerror = function () { n.s = 2; };
    n.w.onmessage = function (e) { var t = typeof e.data === 'string'; if (t && e.data.indexOf('room|') === 0) window.pkRoom = e.data.split('|')[1]; var b = t ? new TextEncoder().encode(e.data) : new Uint8Array(e.data), m = new Uint8Array(b.length + 1); m[0] = t ? 0 : 1; m.set(b, 1); if (n.q.length < 4000) n.q.push(m); };
    return all.push(n) - 1;
  },
  Net_State: function (i) { return window.pkNet[i].s; },
  Net_Text: function (i, s) { var n = window.pkNet[i]; if (n.s === 1) n.w.send(UTF8ToString(s)); },
  Net_Bytes: function (i, p, len) { var n = window.pkNet[i]; if (n.s === 1) n.w.send(HEAPU8.slice(p, p + len)); },
  Net_Next: function (i, p, max) { var m = window.pkNet[i].q.shift(); if (!m) return 0; if (m.length > max) return 0; HEAPU8.set(m, p); return m.length; },
  Net_Close: function (i) { var n = window.pkNet[i]; n.s = 2; if (n.w) setTimeout(function () { n.w.close(); }, 50); },
  // mã phòng trong link mời, chỉ dùng một lần
  Page_Room: function () { var q = new URLSearchParams(location.search), r = parseInt(q.get('room')) || 0; if (r) { q.delete('room'); var s = q.toString(); history.replaceState(null, '', location.pathname + (s ? '?' + s : '')); } return r; },
  Page_Invite: function (text, url) {
    var t = UTF8ToString(text), u = UTF8ToString(url), all = t + '\n' + u, copy = function () { var ask = function () { window.prompt('', all); }; if (navigator.clipboard && window.isSecureContext) navigator.clipboard.writeText(all).catch(ask); else ask(); };
    if (navigator.share && matchMedia('(pointer:coarse)').matches) { navigator.share({ text: t, url: u }).catch(function (e) { if (e.name !== 'AbortError') copy(); }); return 1; } copy(); return 0;
  }
});
