(function ($, window, document) {
    $(document).on("click", ".btnCancelarArea", function () {
        var btnSubmit = $("#" + $(this).data("idbtnsubmit"));
        var descricaoArea = $(this).data("descricao");

        bootbox.confirm("Deseja realmente cancelar a <b>" + descricaoArea + "</b>?", function (result) {
            if (result) btnSubmit.click();
        });
    });
}(window.jQuery, window, document));