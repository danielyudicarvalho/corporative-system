(function ($, window, document) {
    Globalize.culture("pt-BR");

    $.validator.methods.number = function (value, element) {
        return this.optional(element) || !isNaN(Globalize.parseFloat(value));
    };
    $.extend($.validator.methods, {
        range: function (value, element, param) {
            //Use the Globalization plugin to parse the value
            var val = $.global.parseFloat(value);
            return this.optional(element) || val >= param[0] && val <= param[1];
        }
    });

    $(function () {
        $("#ValorPago").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 14, centsLimit: 2, thousandsSeparator: "", centsSeparator: "," });
    });

    $(document).on("click", ".btnBaixar", function () {
        limparAlertDismissible();
        $("#frmBaixarAnuidade").each(function () { this.reset(); });
        var data = JSON.parse(this.name);
        $("#TituloID").val(data.TituloID);
        $("#EmpresaSistemaID").val(data.EmpresaSistemaID);
        $("#NumeroParcela").val(data.NumeroParcela);
        $("#nParcela").text(data.NumeroParcela);
        $("#Exercicio").text(data.Exercicio);
        $("#baixa-manual-modal").modal("show");
    });
}(window.jQuery, window, document));

function finalizarBaixa() {
    $("#frmBaixarAnuidade").each(function () { this.reset(); });

    finalizarRequisicaoAjax();
    $("#baixa-manual-modal").modal("hide");
    $("#tbsAnuidade li:eq(1) a").tab("show");
}