(function ($, window, document) {
    $(function () {

        $("input:file").each(function () {
            var arquivoIDs = $(this).data("arquivoidthumbs");
            var ehPdf = $(this).data("ehpdf");
            var nomeAnexo = $(this).data("nomesanexo");
            var arquivoIdThumbs = verificaValor(arquivoIDs) ? arquivoIDs.split(",") : [];
            var nomes = verificaValor(nomeAnexo) ? nomeAnexo.split(",") : [];
            var pdfs = verificaValor(ehPdf) ? ehPdf.split(",") : [];
            var previw = [];
            var previewConfig = [];

            $.each(arquivoIdThumbs, function (index, value) {
                if (verificaValor(value)) {
                    var urlDelete = window.contentRoot + "DiariaPrestacaoConta/RemoverAnexoRelatorio?arquivoID=_rg_";
                    var pdf = pdfs[index];

                    if (pdf === "true")
                        previw.push("<embed src='/DiariaPrestacaoConta/DownloadRelatorio?arquivoID=" + arquivoIdThumbs[index] + "' style='width: 100%;' height='240' type='application/pdf' />");
                    else
                        previw.push("<img class='img-responsive' src='" + window.contentRoot + "DiariaPrestacaoConta/DownloadRelatorio?arquivoID=" + arquivoIdThumbs[index] + "'" + " alt='" + nomes[index] + "' width='240' height='240'>");

                    urlDelete = urlDelete.replace("_rg_", value);
                    previewConfig.push(new Object({ caption: nomes[index], width: "160px", url: urlDelete, key: value }));
                }
            });

            $(this).fileinput(
                {
                    language: "pt-BR",
                    uploadUrl: window.contentRoot + "DiariaPrestacaoConta/UploadAnexoRelatorio",
                    showCaption: false,
                    showClose: false,
                    uploadAsync: true,
                    overwriteInitial: false,
                    validateInitialCount: true,
                    maxFileCount: $(this).attr("class") !== "" ? 100 : 1,
                    allowedFileExtensions: obterExtensoesAnexo(),
                    initialPreview: verificaValor(arquivoIdThumbs) ? previw : "",
                    initialPreviewConfig: verificaValor(arquivoIdThumbs) ? previewConfig : [{ caption: " ", width: "160px", key: "" }],
                    showRemove: false,
                    uploadExtraData: function () {
                        var tipo = this.$element.data("id");
                        return { id: tipo }
                    }
                }).on("filesuccessremove", function (event, id) {
                    var arquivoID = $("#" + id).find(".kv-file-remove").data("arquivoid");
                    removerAnexo(arquivoID);
                }).on("fileuploaded", function (event, data, previewId, index) {
                    $("#" + previewId).find(".kv-file-remove").data("arquivoid", data.response.arquivoID);
                });
        });

        $(".placa").mask("aaa-9*99");


    });

}(window.jQuery, window, document));

function removerAnexo(arquivoID) {
    $.getJSON(window.contentRoot + "DiariaPrestacaoConta/RemoverAnexoRelatorio", { arquivoID: arquivoID }, function (data) {
        if (data.status === "ok") return;
    });
}