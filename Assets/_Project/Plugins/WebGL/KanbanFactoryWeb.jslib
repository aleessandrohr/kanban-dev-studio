// Ponte JavaScript do Kanban Factory (somente no build WebGL).
mergeInto(LibraryManager.library, {
  // Baixa um arquivo de texto (o JSON da partida) pelo navegador.
  KF_DownloadText: function (fileNamePtr, contentPtr) {
    var name = UTF8ToString(fileNamePtr);
    var content = UTF8ToString(contentPtr);
    var blob = new Blob([content], { type: "application/json" });
    var url = URL.createObjectURL(blob);
    var a = document.createElement("a");
    a.href = url;
    a.download = name;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    setTimeout(function () { URL.revokeObjectURL(url); }, 1000);
  },

  // localStorage (ADR-0040). Navegador sem storage ou em modo restrito: as funções falham sem derrubar o jogo.
  KF_StorageAvailable: function () {
    try {
      var probe = "kanban-factory/__probe";
      window.localStorage.setItem(probe, "1");
      window.localStorage.removeItem(probe);
      return 1;
    } catch (e) {
      return 0;
    }
  },

  KF_StorageGet: function (keyPtr) {
    var value = null;
    try { value = window.localStorage.getItem(UTF8ToString(keyPtr)); } catch (e) { value = null; }
    if (value === null) return null;
    var size = lengthBytesUTF8(value) + 1;
    var buffer = _malloc(size);
    stringToUTF8(value, buffer, size);
    return buffer;
  },

  KF_StorageSet: function (keyPtr, valuePtr) {
    try {
      window.localStorage.setItem(UTF8ToString(keyPtr), UTF8ToString(valuePtr));
      return 1;
    } catch (e) {
      console.warn("Kanban Factory: não foi possível salvar no navegador (" + e.name + ").");
      return 0;
    }
  },

  KF_StorageRemove: function (keyPtr) {
    try { window.localStorage.removeItem(UTF8ToString(keyPtr)); } catch (e) { }
  }
});
