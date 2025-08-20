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
        $("#ValorDevidoAnuidade").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 18, centsLimit: 2, thousandsSeparator: "", centsSeparator: "," });
    });

    $(document).on("change", "#ExercicioAnuidade", function () {
        if (verificaValor(this.value)) {
            $.get(contentRoot + "DividaAtivaAdministrativa/ObterValorAnuidadePasso2", { dividaAtivaID: $("#DividaAtivaID").val(), exercicio: this.value }).success(function (data) {
                $("#ValorDevidoAnuidade").val(data);
            });
        }
        else
            $("#ValorDevidoAnuidade").val("");
    });
    $(document).on("click", "#btnSalvarAvancar", function () {
        $("#formInformacaoProcesso").submit();
    });
}(window.jQuery, document));

function limparCamposAnuidade() {
    $("#ExercicioAnuidade").val("");
    $("#ValorDevidoAnuidade").val("");
    inicializarComponentes();
}