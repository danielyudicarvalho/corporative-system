(function ($, window, document) {
    $(document).on("click", ".btnopcaocalendario", function () {
        var selecionado = this;

        $(".btnopcaocalendario").each(function () {
            if (this !== selecionado) {
                $(this).removeClass("active");
                $(this).find("input").removeAttr("checked");
            }
        });
    });
}(window.jQuery, window, document));