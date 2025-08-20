(function ($, window, document) {
    $(function () {
        $(".btnTooltip").tooltip();
    });

    $(document).on("click", ".btnCancelarCalendario", function () {
        if ($(this).hasClass("disabled")) return;

        var mensagemConfirmacao = $(this).data("mensagemconfirmacao");
        var btnSubmit = $("#" + $(this).data("idbtnsubmit"));

        bootbox.confirm(mensagemConfirmacao, function (result) {
            if (result) btnSubmit.click();
        });
    });
}(window.jQuery, window, document));