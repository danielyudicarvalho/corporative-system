(function ($, window, document) {
    $(function () {
        $("#NumeroProtocolo").mask("9999/999999-9");
    });

    $(document).on("change, blur", "#CpfCnpj", function () {
        switch (this.value.replace(/\D/g, '').length) {
            case 11:
                this.value = FormatarCpf(this.value.replace(/\D/g, ''));
                break;
            case 14:
                this.value = FormatarCnpj(this.value.replace(/\D/g, ''));
                break;
        }
    });
}(window.jQuery, window, document));

function removerModal(modal) {
    inicializarComponentes();
    $("#" + modal).modal("hide");
    setTimeout(function () { $("#modal").empty(); }, 1000);
}
function abrirModal(modal, form) {
    $("#" + modal).find("select").select2();
    $("#" + modal).modal("show");
    rebindForm("#" + form);
}