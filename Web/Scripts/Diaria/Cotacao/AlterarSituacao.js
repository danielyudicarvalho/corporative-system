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
                    var urlDelete = window.contentRoot + "DiariaSolicitacao/RemoverAnexoEmissaoPassagemCotacao?arquivoID=_rg_";
                    var pdf = pdfs[index];

                    if (pdf === "true")
                        previw.push("<embed src='/DiariaSolicitacao/DownloadEmissaoPassagemCotacao?arquivoID=" + arquivoIdThumbs[index] + "' style='width: 100%;' height='240' type='application/pdf' />");
                    else
                        previw.push("<img class='img-responsive' src='" + window.contentRoot + "DiariaSolicitacao/DownloadEmissaoPassagemCotacao?arquivoID=" + arquivoIdThumbs[index] + "'" + " alt='" + nomes[index] + "' width='240' height='240'>");

                    urlDelete = urlDelete.replace("_rg_", value);
                    previewConfig.push(new Object({ caption: nomes[index], width: "160px", url: urlDelete, key: value }));
                }
            });

            $(this).fileinput(
                {
                    language: "pt-BR",
                    uploadUrl: window.contentRoot + "DiariaSolicitacao/UploadAnexoEmissaoPassagemCotacao",
                    showCaption: false,
                    showClose: false,
                    uploadAsync: true,
                    overwriteInitial: false,
                    validateInitialCount: true,
                    maxFileCount: 1,
                    allowedFileExtensions: obterExtensoesAnexo(),
                    initialPreview: verificaValor(arquivoIdThumbs) ? previw : "",
                    initialPreviewConfig: verificaValor(arquivoIdThumbs) ? previewConfig : [{ caption: " ", width: "160px", key: "" }],
                    showRemove: false,
                    uploadExtraData: function () {
                        var tipo = this.$element.data("id");
                        return { id: tipo };
                    }
                }).on("filesuccessremove", function (event, id) {
                    var arquivoID = $("#" + id).find(".kv-file-remove").data("arquivoid");
                    removerAnexo(arquivoID);
                }).on("fileuploaded", function (event, data, previewId, index) {
                    $("#" + previewId).find(".kv-file-remove").data("arquivoid", data.response.arquivoID);
                });
        });
    });

    $(document).on("change", "#SituacaoValorID", function () {
        limparCampos();
        var selected = this.value;
        if (!verificaValor(selected)) return;

        if (selected === "907")
            $("#dvPassagem").removeClass("hide");
        else if (selected === "884" || selected === "914" || selected === "915") {
            $("#dvMotivo").removeClass("hide");

            $.get(window.contentRoot + "DiariaSolicitacao/ObterMotivosPorSituacaoValorIDSelect2", { situacaoValorID: selected }).success(function (data) {
                $("#DiariaMotivoID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
            });
        }
    });
}(window.jQuery, window, document));

function removerAnexo(arquivoID) {
    $.getJSON(window.contentRoot + "DiariaSolicitacao/RemoverAnexoEmissaoPassagemCotacao", { arquivoID: arquivoID }, function (data) {
        if (data.status === "ok") return;
    });
}
function limparCampos() {
    $("#Justificativa").val("");
    $("#DiariaMotivoID").select2("val", "");
    $("#dvPassagem").addClass("hide");
    $("#dvMotivo").addClass("hide");
}