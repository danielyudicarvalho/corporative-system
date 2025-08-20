(function ($, window, document) {
    $(function () {
        $("#NumeroProtocolo").mask("9999/999999-9");
        $("#CPFBeneficiario").mask("999.999.999-99");
        inicializarComponentes();
    });

    $(document).on("change", "#BloquearTodos", function () {
        var input = $("input[name='SolicitacoesBloqueio']");
        input.prop("checked", $(this).is(":checked"));

        if ($(this).is(":checked"))
            input.parent().addClass("active");
        else
            input.parent().removeClass("active");
    });
    $(document).on("click", "#btnBloquear", function () {
        var mensagem = $("input[name='SolicitacoesBloqueio']:checked").length > 1 ? " as solicitações" : " a solicitação";
        bootbox.confirm("Deseja realmente bloquear" + mensagem + "?", function (result) {
            if (result) $("#formBloquearBeneficiarioSolicitacaoDiaria").submit();
        });
    });
}(window.jQuery, window, document));