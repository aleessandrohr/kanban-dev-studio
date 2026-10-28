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
  }
});