$.validator.methods.number = function (value, element) {
    return this.optional(element) || !isNaN(Globalize.parseFloat(value));
};
$.extend(jQuery.validator.methods, {
    range: function (value, element, param) {
        var val = $.global.parseFloat(value);
        return this.optional(element) || (val >= param[0] && val <= param[1]);
    }
});

(function ($, window, document) {
    $(function () {
        $("#Valor").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 14, centsLimit: 2, thousandsSeparator: "", centsSeparator: "," });
    });
}(window.jQuery, window, document));