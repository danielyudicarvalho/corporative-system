(function ($, window, document) {
    $(function () {
        $("#NumeroProtocolo").mask("9999/999999-9");
        $("#CPFBeneficiario").mask("999.999.999-99");
        inicializarComponentes();
    });
}(window.jQuery, window, document));