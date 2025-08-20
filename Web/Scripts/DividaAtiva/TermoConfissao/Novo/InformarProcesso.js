(function ($, document) {
    $(function () {
        inicializarComponentes();
    });

    $("#btnLimparFormularioPesquisarProcessos").on("click", function () {
        $("#NumeroProtocolo").val("");
        $("#NomeInteressado").val("");
        $("#CpfCnpjInteressado").val("");
        $("#resultadoPesquisa").empty();
    });

    $(document).on("change", "input[name='TodosProcessos']", function () {
        if ($("input[name='TodosProcessos']:checked").length > 0) {
            $("input[name='IdsProcessos']").prop("checked", true);
            $("input[name='IdsProcessos']").parent().addClass("active");
        } else {
            $("input[name='IdsProcessos']").prop("checked", false);
            $("input[name='IdsProcessos']").parent().removeClass("active");
        }
    });

}(window.jQuery, document));