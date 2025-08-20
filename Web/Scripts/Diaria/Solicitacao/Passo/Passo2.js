$.validator.methods.number = function (value, element) {
    return this.optional(element) ||
        !isNaN(Globalize.parseFloat(value));
};


jQuery.extend(jQuery.validator.methods,
    {
        range: function (value, element, param) {
            //Use the Globalization plugin to parse the value
            var val = $.global.parseFloat(value);
            return this.optional(element) ||
            (
                val >= param[0] && val <= param[1]);
        }
    });

$(document).ready(function() {
    $("#ValorEventoPagoCrea").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
    $("#ValorEvento").priceFormat({
        allowNegative: false,
        prefix: '',
        suffix: '',
        limit: 18,
        centsLimit: 2,
        thousandsSeparator: '',
        centsSeparator: ','
    });

    $('#HoraInicio').timepicker({ defaultTime : null});
    $('#HoraFim').timepicker({ defaultTime: null });
});