$.validator.methods.number = function (value, element) {
    return this.optional(element) || !isNaN(Globalize.parseFloat(value));
};
jQuery.extend(jQuery.validator.methods, {
    range: function (value, element, param) {
        var val = $.global.parseFloat(value);
        return this.optional(element) || (val >= param[0] && val <= param[1]);
    }
});

(function ($, window, document) {
    $(document).on("change", "#TipoAcompanhamentoValorID", function () {
        $("#dvMetadados").empty();

        if (!verificaValor(this.value)) return;

        $("#dvMetadados").load(window.contentRoot + "DividaAtivaExecutiva/ObterMetadados", { tipo: this.value }, function () {
            configuraInput();
            rebindForm("#frmAnexo");
        });
    });
}(window.jQuery, window, document));

function configuraInput() {
    var dataLimite = new Date();
    $(".calendario").each(function (index, element) {
        configurarCalendarioComLimiteDataFinal($(element), dataLimite);
    });

    $(".logico").bootstrapSwitch();
    $(".decimal").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 18, centsLimit: 2, thousandsSeparator: "", centsSeparator: "," });
    $(".cpf").mask("999.999.999-99");
    $(".cnpj").mask("99.999.999/9999-99");
    $(".opcional").each(function (index, element) {
        $(element).prop("required", false);
        $("label[for='" + element.id + "']>span").remove();
    });
}
function sucessoAnexo() {
    window.location = window.contentRoot + "DividaAtivaExecutiva/Visualizar/" + $("#DividaAtivaCobrancaExecucaoFiscalID").val();
}