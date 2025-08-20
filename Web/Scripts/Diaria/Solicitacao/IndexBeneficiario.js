(function ($, window, document) {
    $(function () {
        $("#NumeroProtocolo").mask("9999/999999-9");
    });

    $(document).on("click", ".copiar", function (e) {
        var link = $(this).attr("href");
        e.preventDefault();
        bootbox.dialog({
            message: $(this).data("mensagem"),
            //title: "Custom title",
            buttons: {
                success: {
                    label: "OK",
                    className: "btn-primary",
                    callback: function () {
                        document.location.href = link;
                    }
                },
                cancel: {
                    label: "Cancelar",
                    className: "btn-default",
                    callback: function () {
                        return;
                    }
                }
            }
        });
    });
}(window.jQuery, window, document));