(function ($, window, document) {
    $(function () {
        $("#NumeroProtocolo").mask("9999/999999-9");
        $("#CPFBeneficiario").mask("999.999.999-99");
        $("#PossuiBloqueioAtivo").bootstrapSwitch();
    });

}(window.jQuery, window, document));

function abrirModalInformarAnexoPagamentoDiaria(diariaSolicitacaoID, numeroProtocolo) {
    var id = diariaSolicitacaoID;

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
    $("#AnexoPagamentoDiaria").fileinput("clear");
    $("#spanNumeroProtocolo").text(numeroProtocolo);
    $("#DiariaSolicitacaoID", "#formInformarAnexoPagamento").val(id);
    $("#modalInformarAnexoPagamentoDiaria").modal("show");
}
function finalizarInformarAnexoPagamentoDiaria() {
    $("#modalInformarAnexoPagamentoDiaria").modal("hide");    
}
function abrirModalInformarAnexoPagamentoReembolso(diariaReembolsoID, numeroProtocolo) {
    var id = diariaReembolsoID;

    $("#AnexoPagamentoReembolso").fileinput("destroy").fileinput({
        language: "pt-BR",
        uploadUrl: window.contentRoot + "DiariaSolicitacao/InformarAnexoPagamentoReembolso",
        showCaption: false,
        showClose: false,
        uploadAsync: true,
        overwriteInitial: false,
        validateInitialCount: true,
        maxFileCount: 1,
        allowedFileExtensions: ["pdf", "p7s"],
        uploadExtraData: function () { return { diariaReembolsoID: id }; }
    }).on("fileuploaded", function (event, data, previewId, index) {
        finalizarInformarAnexoPagamentoReembolso();
    });
    $("#AnexoPagamentoReembolso").fileinput("clear");
    $("#spanNumeroProtocoloReembolso").text(numeroProtocolo);
    $("#modalInformarAnexoPagamentoReembolso").modal("show");
}
function finalizarInformarAnexoPagamentoReembolso() {
    $("#modalInformarAnexoPagamentoReembolso").modal("hide");
    $("#formConsultaGestaoFinanceiroPaginacao").submit();
}