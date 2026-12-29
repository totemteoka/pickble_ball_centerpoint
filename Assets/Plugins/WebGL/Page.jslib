mergeInto(LibraryManager.library, {
  Page_State: function (lang, play) { if (window.pageState) window.pageState(UTF8ToString(lang), play); },
  Page_Inset: function (i) { return window.pageInset ? window.pageInset[i] : 0; }
});
