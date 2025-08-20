(function ($, window, document) {
    $(function () {
        $("#NumeroProtocolo").mask("9999/999999-9");
        $("#CPFBeneficiario").mask("999.999.999-99");
        inicializarComponentes();
    });

    $(document).on("change", "#AprovarTodas", function () {
        var input = $("input[name='SolicitacoesAprovacao']");
        input.prop("checked", $(this).is(":checked"));

        if ($(this).is(":checked"))
            input.parent().addClass("active");
        else
            input.parent().removeClass("active");
    });
    $(document).on("click", "#btnAprovar", function () {
        var mensagem = $("input[name='SolicitacoesAprovacao']:checked").length > 1 ? " as solicitações" : " a solicitação";
        bootbox.confirm("Deseja realmente aprovar" + mensagem + "?", function (result) {
            if (result) $("#formAprovarSolicitacaoDiaria").submit();
        });
    });
}(window.jQuery, window, document));

function onCompleteCarregarModalRejeitarOuSolicitarCorrecao(modal) {
    $("#form" + modal).find("select").select2();
    inicializarComponentes();
    rebindForm($("#form" + modal));

    $("#modal" + modal).modal("show");
}
function onSuccessCarregarModalRejeitarOuSolicitarCorrecao(modal) {
    inicializarComponentes();
    $("#modal" + modal).modal("hide");
}