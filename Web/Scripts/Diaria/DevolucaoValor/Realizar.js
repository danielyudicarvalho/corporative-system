(function ($, window, document) {
    $(function () {
        var arquivoID = $("#ComprovantePagamento").data("arquivoid");
        var ehPdf = $("#ComprovantePagamento").data("ehpdf");
        var nomeAnexo = $("#ComprovantePagamento").data("nomeanexo");
        var previw = [];
        var previewConfig = [];
        var baseUrl = window.contentRoot + "DiariaSolicitacao/";

        if (verificaValor(arquivoID)) {
            if (ehPdf === true)
                previw.push("<embed src='" + baseUrl + "ImagemOuPdfComprovantePagamentoPorArquivoID' style='width: 100%;' height='240' type='application/pdf'/>");
            else
                previw.push("<img class='img-responsive' src='" + baseUrl + "DownloadArquivoComprovantePagamento' alt='" + nomeAnexo + "' width='240' height='240'>");

            previewConfig.push(new Object({ caption: nomeAnexo, width: "160px", url: baseUrl + "RemoverAnexoComprovantePagamento", key: arquivoID }));
        }

        $("#ComprovantePagamento").fileinput({
            language: "pt-BR",
            uploadUrl: baseUrl + "UploadAnexoComprovantePagamento",
            showCaption: false,
            showClose: false,
            uploadAsync: true,
            overwriteInitial: false,
            validateInitialCount: true,
            maxFileCount: 1,
            allowedFileExtensions: obterExtensoesAnexo(),
            initialPreview: verificaValor(arquivoID) ? previw : "",
            initialPreviewConfig: verificaValor(arquivoID) ? previewConfig : [{ caption: "", width: "160px", key: "" }],
            showRemove: false
        }).on("filesuccessremove", function (event, id) {
            removerAnexo();
        }).on("fileuploaded", function (event, data, previewId, index) {
            $("#" + previewId).find(".kv-file-remove").data("arquivoid", data.response.arquivoID);
        });
    });
}(window.jQuery, window, document));

function removerAnexo() {
    $.getJSON(window.contentRoot + "DiariaSolicitacao/RemoverAnexoComprovantePagamento", function (data) {
        if (data.status === "ok") return;
    });
}