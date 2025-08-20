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
        $("#FoiGeradaCDA").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
    });

    $(document).on("switchChange.bootstrapSwitch", "#FoiGeradaCDA", function (event, state) {
        if (state)
            $("#divCDA").show("slow");
        else
            $("#divCDA").hide("slow");
    });
    $(document).on("click", "#btnSalvarAvancar", function () {
        if (!$("#FoiGeradaCDA").bootstrapSwitch("state")) {
            $("#Numero").val("");
            $("#DataEmissao").val("");
            $("#Valor").val("");
        }

        $("#formInformacaoCDA").submit();
    });
    $(document).on("shown.bs.hide", "#modalPesquisaCDA", function () {
        $("#resultadoPesquisa").empty();
        $("#NumeroCertidao").val("");
    });
}(window.jQuery, document));

function selecionarCDA(numero, dataEmissao, valor) {
    $("#Numero").val(verificaValor(numero) ? numero : "");
    $("#Valor").val(verificaValor(valor) ? valor : "");
    $("#DataEmissao").val(verificaValor(dataEmissao) ? dataEmissao : "");
    $("#modalPesquisaCDA").modal("hide");
}