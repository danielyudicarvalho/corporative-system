(function ($, window, document) {

    $(document).on("click", ".disabled", function (e) {
        e.preventDefault();
    });
    $(document).on("click", ".copiar", function (e) {
        var link = $(this).attr("href");
        e.preventDefault();
        bootbox.dialog({
            message: $(this).data("mensagem"),
            buttons: {
                success: {
                    label: "OK",
                    className: "btn-primary",
                    callback: function () { document.location.href = link; }
                },
                cancel: {
                    label: "Cancelar",
                    className: "btn-default",
                    callback: function () { return; }
                }
            }
        });
    });
    $(document).on("click", "#btnAlterarSituacao", function () {
        if ($(this).hasClass("disabled")) return;

        $(".divJustificativaOuMotivo").hide();
        $("#Codigo", "#formModalAlterarSituacao").val($("#Id").val());
        $("#SituacaoValorID", "#formModalAlterarSituacao").find("option").prop("disabled", false);
        $("#SituacaoValorID", "#formModalAlterarSituacao").find("option[value=" + $("#DiariaSituacaoValorID").val() + "]").prop("disabled", true);
        $("#SituacaoValorID", "#formModalAlterarSituacao").select2();
        $("#SituacaoValorID", "#formModalAlterarSituacao").select2("val", "");
        limparAlertDismissible();
        $("#modalAlterarSituacao").modal("show");
    });
    $(document).on("click", "#btnRejeitarDevolucaoValor", function () {
        if ($(this).hasClass("disabled")) return;

        $("#Id", "#formModalRejeitarDevolucao").val($("#Id").val());
        $("#JustificativaRejeicao", "#formModalRejeitarDevolucao").val("");
        $("#ObservacaoRejeicao", "#formModalRejeitarDevolucao").val("");

        $.get(window.contentRoot + "DiariaSolicitacao/ObterMotivosRejeicaoDevolucaoValorSelect2").success(function (data) {
            $("#DiariaMotivoRejeicaoID", "#formModalRejeitarDevolucao").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
        });

        $("#modal-rejeitar-devolucao").modal("show");
    });
    $(document).on("change", "#SituacaoValorID", function () {
        var divJustificativaOuMotivo = $(".divJustificativaOuMotivo");

        if (!verificaValor(this.value) || this.value !== '598') {
            divJustificativaOuMotivo.hide("slow");
            $("#DiariaMotivoID", "#formModalAlterarSituacao").select2("val", "");
            $("#JustificativaRejeicaoCorrecao", "#formModalAlterarSituacao").val("");
            return;
        }

        $.get(window.contentRoot + "DiariaSolicitacao/Select2QueryMotivosAlterarSituacao", { situacaoValorID: this.value }).success(function (data) {
            $("#DiariaMotivoID", "#formModalAlterarSituacao").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
            divJustificativaOuMotivo.show("slow");
        });
    });
    $(document).on("click", ".docProcesso", function () {
        var id = $(this).data("id");
        if (!verificaValor(id))
            return;
        $("#" + id + "_dvCarregaDocumento").load(window.contentRoot + "DiariaSolicitacao/CarregarDocumentoVisualizacao", { id: id });
    });
    $(document).on("click", ".btnRotacionar", function () {
        var id = $(this).attr("data-id-img");
        rotacionar += 90;
        if (rotacionar === 360) {
            rotacionar = 0;
        }
        $("#" + id).rotate(rotacionar);
    });
    $(document).on("click", "#btnInformarPagamento", function () {
        if ($(this).hasClass("disabled")) return;

        $("#AnexoPagamentoDiaria").fileinput("destroy").fileinput({
            language: "pt-BR",
            uploadUrl: window.contentRoot + "DiariaSolicitacao/UploadAnexoPagamento",
            showCaption: false,
            showClose: false,
            uploadAsync: true,
            overwriteInitial: false,
            validateInitialCount: true,
            maxFileCount: 1,
            allowedFileExtensions: ["pdf", "p7s"],
        });

        $("#EhVisualizacao", "#formInformarAnexoPagamento").val(true);
        $("#DiariaSolicitacaoID", "#formInformarAnexoPagamento").val($("#DiariaSolicitacaoID").val());
        $("#AnexoPagamentoDiaria").fileinput("clear");
        $("#spanNumeroProtocolo").text($("#ProtocoloFormatado").val());
        $("#modalInformarAnexoPagamentoDiaria").modal("show");
    });
    $(document).on("click", "#btnCancelar", function () {
        if ($(this).hasClass("disabled")) return;

        bootbox.confirm("Deseja realmente cancelar a solicitação de diária?", function (result) {
            if (!result) return;

            limparAlertDismissible();
            $("#Codigo", "#formModalCancelarSolicitacao").val($("#Id").val());
            $("#JustificativaRejeicaoCorrecao", "#formModalCancelarSolicitacao").val("");
            $("#modalCancelarSolicitacao").modal("show");
        });
    });
}(window.jQuery, window, document));


function finalizarInformarAnexoPagamentoDiaria() {
    $("#modalInformarAnexoPagamentoDiaria").modal("hide");
    location.reload();    
}

function finalizarFechandoModal(modal) {
    $("#" + modal).modal("hide");
    inicializarComponentes();
}
function abrirModalInformarAnexoPagamentoReembolso(id, diariaReembolsoID, numeroProtocolo) {
    $("#AnexoPagamentoReembolso").fileinput({
        language: "pt-BR",
        uploadUrl: window.contentRoot + "DiariaSolicitacao/UploadAnexoComprovantePagamentoReembolso",
        showCaption: false,
        showClose: false,
        uploadAsync: true,
        overwriteInitial: false,
        validateInitialCount: true,
        maxFileCount: 1,
        allowedFileExtensions: ["pdf", "p7s"]
    }).on("fileuploaded", function (event, data, previewId, index) {
        $("#formModalInformarAnexoPagamentoReembolso").submit();
    });

    $("#Codigo", "#formModalInformarAnexoPagamentoReembolso").val(id);
    $("#DiariaReembolsoID", "#formModalInformarAnexoPagamentoReembolso").val(diariaReembolsoID);
    $("#AnexoPagamentoReembolso").fileinput("clear");
    $("#spanNumeroProtocoloReembolso").text(numeroProtocolo);
    $("#modalInformarAnexoPagamentoReembolso").modal("show");
}