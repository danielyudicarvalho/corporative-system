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
                var urlDelete = window.contentRoot + "DiariaSolicitacao/RemoverAnexoEmpenho?arquivoID=_rg_";
                var pdf = pdfs[index];

                if (pdf === "true")
                    previw.push("<embed src='/DiariaSolicitacao/DownloadEmpenhoPdfPorArquivoID?arquivoID=" + arquivoIdThumbs[index] + "' style='width: 100%;' height='240' type='application/pdf' />");
                else
                    previw.push("<img class='img-responsive' src='" + window.contentRoot + "DiariaSolicitacao/DownloadArquivoEmpenho?arquivoID=" + arquivoIdThumbs[index] + "'" + " alt='" + nomes[index] + "' width='240' height='240'>");

                urlDelete = urlDelete.replace("_rg_", value);
                previewConfig.push(new Object({ caption: nomes[index], width: "160px", url: urlDelete, key: value }));
            }
        });

        $("#Anexos").fileinput({
            language: "pt-BR",
            uploadUrl: window.contentRoot + "DiariaSolicitacao/UploadAnexoEmpenho",
            showCaption: false,
            showClose: false,
            uploadAsync: true,
            overwriteInitial: false,
            validateInitialCount: true,
            maxFileCount: $("#Anexos").attr("class") !== "" ? 100 : 1,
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

        $("#UsuarioIds", "#formEmpenho").select2({
            language: "pt-BR",
            placeholder: "Pesquise informando o Nome, E-mail ou CPF",
            allowClear: true,
            multiple: true,
            minimumInputLength: 3,
            ajax: {
                url: contentRoot + "DiariaSolicitacao/ObterUsuariosLotadosEmAreasAtivasSelect2",
                dataType: "json",
                delay: 500,
                data: function (params) {
                    return { q: params.term, page: params.page };
                },
                processResults: function (data, page) {
                    return { results: data };
                },
                cache: true
            }
        });
    });

}(window.jQuery, window, document));

function removerAnexo(arquivoID) {
    $.getJSON(window.contentRoot + "DiariaSolicitacao/RemoverAnexoEmpenho", { arquivoID: arquivoID }, function (data) {
        if (data.status === "ok") return;
    });
}