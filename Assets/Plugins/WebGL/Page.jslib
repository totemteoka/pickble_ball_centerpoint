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
