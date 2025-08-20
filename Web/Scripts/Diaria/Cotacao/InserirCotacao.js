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
                    var urlDelete = window.contentRoot + "DiariaSolicitacao/RemoverAnexoCotacao?arquivoID=_rg_";
                    var pdf = pdfs[index];

                    if (pdf === "true")
                        previw.push("<embed src='/DiariaSolicitacao/DownloadCotacao?arquivoID=" + arquivoIdThumbs[index] + "' style='width: 100%;' height='240' type='application/pdf' />");
                    else
                        previw.push("<img class='img-responsive' src='" + window.contentRoot + "DiariaSolicitacao/DownloadCotacao?arquivoID=" + arquivoIdThumbs[index] + "'" + " alt='" + nomes[index] + "' width='240' height='240'>");

                    urlDelete = urlDelete.replace("_rg_", value);
                    previewConfig.push(new Object({ caption: nomes[index], width: "160px", url: urlDelete, key: value }));
                }
            });

            $(this).fileinput(
                {
                    language: "pt-BR",
                    uploadUrl: window.contentRoot + "DiariaSolicitacao/UploadAnexoCotacao",
                    showCaption: false,
                    showClose: false,
                    uploadAsync: true,
                    overwriteInitial: false,
                    validateInitialCount: true,
                    maxFileCount: $(this).attr("class") !== "" ? 100 : 1,
                    allowedFileExtensions: obterExtensoesAnexo(),
                    initialPreview: verificaValor(arquivoIdThumbs) ? previw : "",
                    initialPreviewConfig: verificaValor(arquivoIdThumbs) ? previewConfig : [{ caption: " ", width: "160px", key: "" }],
                    showRemove: false

                }).on("filesuccessremove", function (event, id) {
                    var arquivoID = $("#" + id).find(".kv-file-remove").data("arquivoid");
                    removerAnexo(arquivoID);

                    if ($(".kv-file-remove").length <= 0) $("#Anexos").val("");
                }).on("fileuploaded", function (event, data, previewId, index) {
                    $("#" + previewId).find(".kv-file-remove").data("arquivoid", data.response.arquivoID);
                    $("#Anexos").val("1");
                });
        });

    });

}(window.jQuery, window, document));

function removerAnexo(arquivoID) {
    $.getJSON(window.contentRoot + "DiariaSolicitacao/RemoverAnexoCotacao", { arquivoID: arquivoID }, function (data) {
        if (data.status === "ok") return;
    });
}