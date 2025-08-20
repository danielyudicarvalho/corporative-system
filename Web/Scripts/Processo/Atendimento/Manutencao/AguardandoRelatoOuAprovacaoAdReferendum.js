(function ($, window, document) {
    $(function () {
        $("#NumeroProtocoloProcesso").mask("9999/999999-9");
    });

    $(document).on("change, blur", "#CpfCnpj", function () {
        switch (this.value.replace(/\D/g, "").length) {
        case 11:
            this.value = FormatarCpf(this.value.replace(/\D/g, ''));
            break;
        case 14:
            this.value = FormatarCnpj(this.value.replace(/\D/g, ''));
            break;
        }
    });
}(window.jQuery, window, document));