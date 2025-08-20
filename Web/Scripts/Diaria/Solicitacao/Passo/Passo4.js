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
                var urlDelete = window.contentRoot + "DiariaSolicitacao/MarcarAnexoPasso4ParaSerCancelado?diariaSolicitacaoID=" + $("#DiariaSolicitacaoID").val() + "&arquivoID=_rg_";
                var pdf = pdfs[index];

                if (pdf === "true")
                    previw.push("<embed src='/Anexo/PdfPorArquivoID?arquivoID=" + arquivoIdThumbs[index] + "' style='width: 100%;' height='240' type='application/pdf' />");
                else
                    previw.push("<img class='img-responsive' src='" + window.contentRoot + "Anexo/DownloadArquivo?arquivoID=" + arquivoIdThumbs[index] + "'" + " alt='" + nomes[index] + "' width='240' height='240'>");

                urlDelete = urlDelete.replace("_rg_", value);
                previewConfig.push(new Object({ caption: nomes[index], width: "160px", url: urlDelete, key: value }));
            }
        });

        $("#Anexos").fileinput({
            language: "pt-BR",
            uploadUrl: window.contentRoot + "DiariaSolicitacao/UploadAnexoPasso4",
            showCaption: false,
            showClose: false,
            uploadAsync: true,
            overwriteInitial: false,
            validateInitialCount: true,
            maxFileCount: 100,
            allowedFileExtensions: obterExtensoesAnexo(),
            initialPreview: verificaValor(arquivoIdThumbs) ? previw : "",
            initialPreviewConfig: verificaValor(arquivoIdThumbs) ? previewConfig : [{ caption: " ", width: "160px", key: "" }],
            showRemove: false,
            uploadExtraData: function () {
                return { diariaSolicitacaoID: $("#DiariaSolicitacaoID").val() };
            }
        }).on("filesuccessremove", function (event, id) {
            var arquivoID = $("#" + id).find(".kv-file-remove").data("arquivoid");
            removerAnexo(arquivoID);
        }).on("fileuploaded", function (event, data, previewId, index) {
            $("#" + previewId).find(".kv-file-remove").data("arquivoid", data.response.arquivoID);
        });
    });
}(window.jQuery, window, document));

function removerAnexo(arquivoID) {
    $.getJSON(window.contentRoot + "DiariaSolicitacao/MarcarAnexoPasso4ParaSerCancelado", { diariaSolicitacaoID: $("#DiariaSolicitacaoID").val(), arquivoID: arquivoID }, function (data) {
        if (data.status === "ok") return;
    });
}