$.validator.methods.number = function (value, element) {
    return this.optional(element) ||
        !isNaN(Globalize.parseFloat(value));
};
jQuery.extend(jQuery.validator.methods, {
    range: function (value, element, param) {
        //Use the Globalization plugin to parse the value
        var val = $.global.parseFloat(value);
        return this.optional(element) || (
            val >= param[0] && val <= param[1]);
    }
});

Globalize.culture('pt-BR');

$("#Valor").priceFormat({ allowNegative: false, prefix: '', suffix: '', limit: 18, centsLimit: 2, thousandsSeparator: '', centsSeparator: ',' });


function finalizarCadastroOrgaoJulgador() {
    $("#orgao-modal").modal("hide");
    Mensagem({
        texto: "Foro cadastrado com sucesso!",
        tipo: "info",
        okbutton: false,
        dialog: false
    });

    $.get(contentRoot + "DividaAtivaExecutiva/ObterOrgaosJulgadoresSelec2").success(function (data) {
        $("#OrgaoJulgadorID").empty()
            .select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data })
            .select2("val", "");
    });
}


$(document).on("show.bs.modal", "#orgao-modal", function () {
    $("#Descricao", "#frmOrgao").val("");
    limparAlertDismissible();
});

$(document).on("click", "#btnOrgao", function () {
    if ($(this).hasClass("disabled")) return;
    $("#orgao-modal").modal("show");
});

