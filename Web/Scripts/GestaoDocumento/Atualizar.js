(function ($, window, document) {
    $(function () {
        var baseUrl = window.contentRoot + "GeDoc/";
        var arquivoOriginalID = $("#AnexoOriginal").data("arquivoid");
        var nomeAnexoOriginal = $("#AnexoOriginal").data("nomeanexo");
        var previwOriginal = [];
        var previewConfigOriginal = [];

        var arquivoVisualizacaoID = $("#AnexoVisualizacao").data("arquivoid");
        var nomeAnexoVisualizacao = $("#AnexoVisualizacao").data("nomeanexo");
        var anexoVisualizacaoEhPdf = $("#AnexoVisualizacao").data("ehpdf");
        var previwVisualizacao = [];
        var previewConfigVisualizacao = [];

        if (verificaValor(arquivoOriginalID)) {
            var icone = "fa fa-file" + (nomeAnexoOriginal.match(/(doc|docx)$/i) ? "-word-o" : nomeAnexoOriginal.match(/(xls|xlsx)$/i) ? "-excel-o" : nomeAnexoOriginal.match(/(ppt|pptx)$/i) ? "-powerpoint-o" : "");
            previwOriginal.push("<i class='" + icone + "'></i>");
            previewConfigOriginal.push({ type: "office", caption: nomeAnexoOriginal, width: "160px", url: baseUrl + "RemoverAnexoDocumentoAtualizacao?original=true", key: arquivoOriginalID });
        }

        if (verificaValor(arquivoVisualizacaoID)) {
            if (anexoVisualizacaoEhPdf) {
                var urlVisualizacao = baseUrl + "PdfAnexoDocumentoVisualizacaoAtualizacao";
                previwVisualizacao.push("<embed src='" + urlVisualizacao + "' style='width: 100%;' height='240' type='application/pdf'/>");
                previewConfigVisualizacao.push({ type: "pdf", caption: nomeAnexoVisualizacao, width: "160px", url: baseUrl + "RemoverAnexoDocumentoAtualizacao?original=false", key: arquivoVisualizacaoID });
            }
            else {
                var icone = "fa fa-file" + (nomeAnexoVisualizacao.match(/(doc|docx)$/i) ? "-word-o" : nomeAnexoVisualizacao.match(/(xls|xlsx)$/i) ? "-excel-o" : nomeAnexoVisualizacao.match(/(ppt|pptx)$/i) ? "-powerpoint-o" : "");
                previwVisualizacao.push("<i class='" + icone + "'></i>");
                previewConfigVisualizacao.push({ type: "office", caption: nomeAnexoVisualizacao, width: "160px", url: baseUrl + "RemoverAnexoDocumentoAtualizacao?original=true", key: arquivoVisualizacaoID });
            }
        }

        $("#AnexoOriginal").fileinput({
            language: "pt-BR",
            uploadUrl: baseUrl + "UploadAnexoDocumentoAtualizacao",
            showCaption: false,
            showClose: false,
            uploadAsync: true,
            overwriteInitial: false,
            validateInitialCount: true,
            maxFileCount: 1,
            maxFileSize: 5120,
            previewFileExtSettings: {
                "doc": function (ext) {
                    return ext.match(/(doc|docx)$/i);
                },
                "xls": function (ext) {
                    return ext.match(/(xls|xlsx)$/i);
                },
                "ppt": function (ext) {
                    return ext.match(/(ppt|pptx)$/i);
                },
                "bpm": function (ext) {
                    return ext.match(/(bpm)$/i);
                }
            },
            initialPreview: verificaValor(arquivoOriginalID) ? previwOriginal : "",
            initialPreviewConfig: verificaValor(arquivoOriginalID) ? previewConfigOriginal : [{ caption: "", width: "160px", key: "" }],
            showRemove: false,
            uploadExtraData: function () {
                return { original: true };
            }
        }).on("filesuccessremove", function (event, id) {
            removerAnexo(true);
        }).on("fileuploaded", function (event, data, previewId, index) {
            $("#" + previewId).find(".kv-file-remove").data("arquivoid", data.response.arquivoID);
        });
        $("#AnexoVisualizacao").fileinput({
            language: "pt-BR",
            uploadUrl: baseUrl + "UploadAnexoDocumentoAtualizacao",
            showCaption: false,
            showClose: false,
            uploadAsync: true,
            overwriteInitial: false,
            validateInitialCount: true,
            maxFileCount: 1,
            maxFileSize: 5120,
            previewFileExtSettings: {
                "doc": function (ext) {
                    return ext.match(/(doc|docx)$/i);
                },
                "xls": function (ext) {
                    return ext.match(/(xls|xlsx)$/i);
                },
                "ppt": function (ext) {
                    return ext.match(/(ppt|pptx)$/i);
                },
                "bpm": function (ext) {
                    return ext.match(/(bpm)$/i);
                },
                "pdf": function (ext) {
                    return ext.match(/(pdf)$/i);
                }
                ,
                "p7s": function (ext) {
                    return ext.match(/(p7s)$/i);
                }
            },
            initialPreview: verificaValor(arquivoVisualizacaoID) ? previwVisualizacao : "",
            initialPreviewConfig: verificaValor(arquivoVisualizacaoID) ? previewConfigVisualizacao : [{ caption: "", width: "160px", key: "" }],
            showRemove: false,
            uploadExtraData: function () {
                return { original: false };
            }
        }).on("filesuccessremove", function (event, id) {
            removerAnexo(false);
        }).on("fileuploaded", function (event, data, previewId, index) {
            $("#" + previewId).find(".kv-file-remove").data("arquivoid", data.response.arquivoID);
        });
    });

    $(document).on("click", "#btnAdicionarPalavra", function () {
        var geDocPalavraChaveID = $("#GeDocPalavraChaveID").select2("val");

        if (!verificaValor(geDocPalavraChaveID)) {
            Mensagem({ texto: "Obrigatório informar a palavra chave!", dialog: false, okbutton: false, tipo: "erro", divPai: "divDropPalavras" });
            return;
        }

        $("#GeDocPalavraChaveID", "#formAdicionarPalavra").val(geDocPalavraChaveID);
        $("#Descricao", "#formAdicionarPalavra").val($("#GeDocPalavraChaveID").select2("data")[0].text);
        $("#formAdicionarPalavra").submit();
    });
    $(document).on("change", "#AreaID", function () {
        $("#ServicoID").empty();
        $("#ServicoID").select2("val", "");

        if (!verificaValor(this.value)) return;

        $.get(window.contentRoot + "GeDoc/ObterServicosAtivosPorAreaAtualizacao", { areaID: this.value }).success(function (data) {
            $("#ServicoID").select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
        });
    });
    $(document).on("click", "#btnSalvarAtualizacaoDocumento", function () {
        bootbox.confirm({
            message: "Deseja realmente atualizar o documento?",
            buttons: {
                confirm: { label: "Sim", className: "btn-primary" },
                cancel: { label: "Não", className: "btn-default" }
            },
            callback: function (result) {
                if (result) $("#formAtualizarDocumento").submit();
            }
        });
    });
}(window.jQuery, window, document));

function removerAnexo(original) {
    $.getJSON(window.contentRoot + "GeDoc/RemoverAnexoDocumentoAtualizacao?original=" + original, function (data) {
        if (data.status === "ok") return;
    });
}
function fecharModalCadastrarPalavraChave() {
    $("#Descricao", "#formCadastrarPalavraChave").val("");
    $("#divDropPalavras").find("select").select2();

    inicializarComponentes();
    $("#modalCadastrarPalavraChave").modal("hide");
}
function onSuccessAdicionarPalavraChave() {
    $("#GeDocPalavraChaveID").select2("val", "");

    inicializarComponentes();
}
function onFailureAdicionarPalavraChave(erro) {
    $("#divDropPalavras").prepend(erro.responseText);
}