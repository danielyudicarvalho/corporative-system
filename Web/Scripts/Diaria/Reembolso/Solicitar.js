$.validator.methods.number = function (value, element) {
    return this.optional(element) || !isNaN(Globalize.parseFloat(value));
};
$.extend(jQuery.validator.methods, {
    range: function (value, element, param) {
        var val = $.global.parseFloat(value);
        return this.optional(element) || val >= param[0] && val <= param[1];
    }
});

(function ($, window, document) {
    $(function () {
        var arquivoIDs = $("#Anexos").data("arquivoidthumbs");
        var ehPdf = $("#Anexos").data("ehpdf");
        var nomeAnexo = $("#Anexos").data("nomesanexo");
        var arquivoIdThumbs = verificaValor(arquivoIDs) ? arquivoIDs.split(",") : [];
        var nomes = verificaValor(nomeAnexo) ? nomeAnexo.split(",") : [];
        var pdfs = verificaValor(ehPdf) ? ehPdf.split(",") : [];
        var previw = [];
        var previewConfig = [];

        $.each(arquivoIdThumbs, function (index, value) {
            if (verificaValor(value)) {
                var urlDelete = window.contentRoot + "DiariaSolicitacao/RemoverAnexoReembolso/_rg_";
                var pdf = pdfs[index];

                if (pdf === "true")
                    previw.push("<embed src='/DiariaSolicitacao/PdfReembolsoPorArquivoID/" + arquivoIdThumbs[index] + "' style='width: 100%;' height='240' type='application/pdf' />");
                else
                    previw.push("<img class='img-responsive' src='" + window.contentRoot + "DiariaSolicitacao/DownloadArquivoReembolso/" + arquivoIdThumbs[index] + "'" + " alt='" + nomes[index] + "' width='240' height='240'>");

                urlDelete = urlDelete.replace("_rg_", value);
                previewConfig.push(new Object({ caption: nomes[index], width: "160px", url: urlDelete, key: value }));
            }
        });

        $("#Anexos").fileinput({
            language: "pt-BR",
            uploadUrl: window.contentRoot + "DiariaSolicitacao/UploadAnexoReembolso",
            showCaption: false,
            showClose: false,
            uploadAsync: true,
            overwriteInitial: false,
            validateInitialCount: true,
            maxFileCount: 100,
            allowedFileExtensions: obterExtensoesAnexo(),
            initialPreview: verificaValor(arquivoIdThumbs) ? previw : "",
            initialPreviewConfig: verificaValor(arquivoIdThumbs) ? previewConfig : [{ caption: " ", width: "160px", key: "" }],
            showRemove: false
        }).on("filesuccessremove", function (event, id) {
            var arquivoID = $("#" + id).find(".kv-file-remove").data("arquivoid");
            removerAnexo(arquivoID);
        }).on("fileuploaded", function (event, data, previewId, index) {
            $("#" + previewId).find(".kv-file-remove").data("arquivoid", data.response.arquivoID);
        });
        $("#Valor").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 14, centsLimit: 2, thousandsSeparator: "", centsSeparator: "," });
    });
}(window.jQuery, window, document));

function removerAnexo(arquivoID) {
    $.getJSON(window.contentRoot + "DiariaSolicitacao/RemoverAnexoReembolso", { id: arquivoID }, function (data) {
        if (data.status === "ok") return;
    });
}