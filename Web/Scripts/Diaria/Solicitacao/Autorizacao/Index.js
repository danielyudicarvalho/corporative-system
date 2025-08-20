(function ($, window, document) {
    $(function () {
        $("#NumeroProtocolo").mask("9999/999999-9");
        $("#CPFBeneficiario").mask("999.999.999-99");
        inicializarComponentes();
    });

    $(document).on("change", "#AprovarTodasDiaria", function () {
        var input = $("input[class='ckbAutorizacaoDiaria']");
        input.prop("checked", $(this).is(":checked"));

        if ($(this).is(":checked"))
            input.parent().addClass("active");
        else
            input.parent().removeClass("active");
    });
    $(document).on("click", "#btnAprovarDiaria", function () {
        if ($("input[class='ckbAutorizacaoDiaria']:checked").length <= 0) {
            bootbox.alert("Selecione ao menos uma solicitação de diária para aprovar!");
            return;
        }
        var mensagem = $("input[class='ckbAutorizacaoDiaria']:checked").length > 1 ? " as solicitações" : " a solicitação";
        bootbox.confirm("Deseja realmente autorizar" + mensagem + "?", function (result) {
            if (result) $("#formAprovarSolicitacaoDiaria").submit();
        });
    });
    $(document).on("click", ".indeferirDiaria", function (e) {
        e.preventDefault();

        $("#DiariaSolicitacaoID", "#frmIndeferirSolicitacao").val($(this).data("id"));
        $("#Beneficiario", "#frmIndeferirSolicitacao").text($(this).data("beneficiario"));
        $("#NumeroProtocoloFormatado", "#frmIndeferirSolicitacao").text($(this).data("protocolo"));
        $("#DiariaMotivoID", "#frmIndeferirSolicitacao").select2("val", "");
        $("#JustificativaRejeicaoCorrecao", "#frmIndeferirSolicitacao").val("");
        $("#modal-indeferir-solicitacao").modal("show");
    });

    $(document).on("click", ".autorizarDiaria", function (e) {
        e.preventDefault();
        $("#DiariaSolicitacaoID", "#frmAutorizarSolicitacao").val($(this).data("id"));
        $("#Beneficiario", "#frmAutorizarSolicitacao").text($(this).data("beneficiario"));
        $("#SituacaoMotivo", "#frmAutorizarSolicitacao").text($(this).data("situacaomotivo"));
        $("#NumeroProtocoloFormatado", "#frmAutorizarSolicitacao").text($(this).data("protocolo"));
        $("#JustificativaAutorizacao", "#frmIndeferirSolicitacao").val("");
        $("#modal-autorizar-solicitacao").modal("show");
    });

    $(document).on("change", "#AprovarTodosReembolso", function () {
        var input = $("input[class='ckbAutorizacaoReembolso']");
        input.prop("checked", $(this).is(":checked"));

        if ($(this).is(":checked"))
            input.parent().addClass("active");
        else
            input.parent().removeClass("active");
    });

    $(document).on("click", "#btnAprovarReembolso", function () {
        if ($("input[class='ckbAutorizacaoReembolso']:checked").length <= 0) {
            bootbox.alert("Selecione ao menos uma solicitação de reembolso para aprovar!");
            return;
        }
        var mensagem = $("input[class='ckbAutorizacaoReembolso']:checked").length > 1 ? " os reembolsos" : " o reembolso";
        bootbox.confirm("Deseja realmente autorizar" + mensagem + "?", function (result) {
            if (result) $("#formAprovarSolicitacaoReembolso").submit();
        });
    });
    $(document).on("click", ".indeferirReembolso", function (e) {
        e.preventDefault();

        $("#DiariaReembolsoID", "#frmIndeferirReembolso").val($(this).data("id"));
        $("#Beneficiario", "#frmIndeferirReembolso").text($(this).data("beneficiario"));
        $("#NumeroProtocoloFormatado", "#frmIndeferirReembolso").text($(this).data("protocolo"));
        $("#DiariaMotivoIndeferimentoID", "#frmIndeferirReembolso").select2("val", "");
        $("#JustificativaIndeferimento", "#frmIndeferirReembolso").val("");
        $("#modal-indeferir-reembolso").modal("show");
    });
}(window.jQuery, window, document));

function fecharModalIndeferimento() {
    inicializarComponentes();
    $("#modal-indeferir-solicitacao").modal("hide");
}
function fecharModalIndeferimentoReembolso() {
    inicializarComponentes();
    $("#modal-indeferir-reembolso").modal("hide");
}

function fecharModalAutorizacao() {
    inicializarComponentes();
    $("#modal-autorizar-solicitacao").modal("hide");
}