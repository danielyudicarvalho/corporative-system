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


function limparCampos() {
    $("#ValorLimite").val("");
    $("#DataValidade").val("");
    $("#TipoBeneficiarioValorID").select2("val", "");

    selecionarTodos(false);
    $("#ckbTodos").bootstrapSwitch("state", false);

    $("#dvLimite").addClass("hide");
    $("#dvUf").addClass("hide");
    $("#dvBeneficiario").addClass("hide");
}


$(document).on("change", "#EspecieValorID", function () {

    limparCampos();

    var selected = this.value;
    if (!verificaValor(selected)) return;

    if (selected === '849')
        $("#dvLimite").removeClass("hide");
    else if (selected === '848')
        $("#dvUf").removeClass("hide");
    else if (selected === '846') {
        $("#dvBeneficiario").removeClass("hide");
        $("#dvUf").removeClass("hide");
    }

});

$(document).on("focus",
    "#Exercicio",
    function () {
        $(this).keypress(somenteNumeros);
    });


$("#ckbTodos").on("switchChange.bootstrapSwitch",
    function (event, state) {
        selecionarTodos(state);
    });


$(document).ready(function () {

    $("#ckbTodos").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
    $(".valor").priceFormat({
        allowNegative: false,
        prefix: '',
        suffix: '',
        limit: 18,
        centsLimit: 2,
        thousandsSeparator: '',
        centsSeparator: ','
    });
});

function selecionarTodos(source) {
    $("input[name='UfsSelecionadas']").each(function (index) {
        if (source) {
            $(this).parent().addClass("active");
        } else {
            $(this).parent().removeClass("active");
        }

        this.checked = source;
    });
}