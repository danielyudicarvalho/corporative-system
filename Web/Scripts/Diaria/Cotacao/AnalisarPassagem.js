$.validator.methods.number = function (value, element) {
    return this.optional(element) || !isNaN(Globalize.parseFloat(value));
};
$.extend(jQuery.validator.methods, {
    range: function (value, element, param) {
        var val = $.global.parseFloat(value);
        return this.optional(element) || val >= param[0] && val <= param[1];
    }
});

(function ($, window, document) {
    $(function () {
        $(".data").each(function (index, element) {
            var dataHoraInicio = $(element).data("datahorainicio");
            var dataPrevisaoVoo = $(element).data("dataprevisaovoo");

            var dataHoraInicioSplit = dataHoraInicio.split("/");
            dataHoraInicio = new Date(dataHoraInicioSplit[2].substring(0, 4), dataHoraInicioSplit[1] - 1, dataHoraInicioSplit[0]);

            if (!verificaValor(dataPrevisaoVoo))
                configurarCalendarioComLimiteDataInicialFinal($(element), dataHoraInicio, dataHoraInicio);
            else {
                var dataPrevisaoVooSplit = dataPrevisaoVoo.split("/");
                dataPrevisaoVoo = new Date(dataPrevisaoVooSplit[2].substring(0, 4), dataPrevisaoVooSplit[1] - 1, dataPrevisaoVooSplit[0]);

                configurarCalendarioComLimiteDataInicialFinal($(element), dataHoraInicio, dataPrevisaoVoo);
            }
        });
        $(".hora").timepicker({ defaultTime: null });
        $(".decimal").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 18, centsLimit: 2, thousandsSeparator: ".", centsSeparator: "," });

        rebindForm("#formAnalisarPassagem");
    });
}(window.jQuery, window, document));