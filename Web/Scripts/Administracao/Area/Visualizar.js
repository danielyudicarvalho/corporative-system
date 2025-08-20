(function ($, window, document) {

    $(document).on("click", "#btnNovoCargo", function () {
        if ($(this).hasClass("disabled")) return;

        $("#AreaID", "#frmCargo").val($(this).data("id"));

        $.get(contentRoot + "Area/ObterCargosAtivosSelect2").success(function (data) {
            $("#CargoID", "#frmCargo").empty().select2({
                language: "pt-BR",
                placeholder: "Selecione...",
                allowClear: true,
                data: data
            }).select2("val", null);
        });

        $.get(contentRoot + "Area/ObterCargosAtivosPorAreaSelect2", { areaID: $(this).data("id") }).success(function (data) {
            $("#CargoPaiID", "#frmCargo").empty().select2({
                language: "pt-BR",
                placeholder: "Selecione...",
                allowClear: true,
                data: data
            }).select2("val", null);
        });

        $("#QtdMaximaCargo", "#frmCargo").val("");

        limparAlertDismissible();

        $("#cargo-modal").modal("show");
    });
}(window.jQuery, window, document));


function finalizarCargo() {
    $("#cargo-modal").modal("hide");
}