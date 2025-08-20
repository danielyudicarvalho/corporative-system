(function ($, document) {

    $.validator.methods.number = function (value, element) {
        return this.optional(element) || !isNaN(Globalize.parseFloat(value));
    };
    $.extend(jQuery.validator.methods, {
        range: function (value, element, param) {
            var val = $.global.parseFloat(value);
            return this.optional(element) || (val >= param[0] && val <= param[1]);
        }
    });

    $(function () {
        Globalize.culture("pt-BR");
        $("#Valor").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 18, centsLimit: 2, thousandsSeparator: "", centsSeparator: "," });
        $("#NumeroAR").mask("aa 99999999 9 aa");
        $("#FoiGeradaCartaCobranca").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
    });

    $(document).on("focusout", "#NumeroAR", function () {
        this.value = this.value.toLocaleUpperCase();
    });
    $(document).on("switchChange.bootstrapSwitch", "#FoiGeradaCartaCobranca", function (event, state) {
        if (state) {
            $("#divCartaCobranca").show("slow");
        }
        else {
            $("#divCartaCobranca").hide("slow");
            $("#AREnviado").bootstrapSwitch("state", false);
        }
    });
    $(document).on("click", "#btnSalvarAvancar", function () {
        if (!$("#FoiGeradaCartaCobranca").bootstrapSwitch("state")) {
            $("#NumeroAR").val("");
            $("#DataPostagemAR").val("");
            $("#DataRecebimentoAR").val("");
            $("#DataVencimento").val("");
            $("#DataEmissao").val("");
            $("#Valor").val("");
        }

        $("#formInformacaoCartaCobranca").submit();
    });
}(window.jQuery, document));