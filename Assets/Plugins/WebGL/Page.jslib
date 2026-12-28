mergeInto(LibraryManager.library, {
  Page_State: function (vi, play) { if (window.pageState) window.pageState(!!vi, play); },
  Page_Inset: function (i) { return window.pageInset ? window.pageInset[i] : 0; }
});
