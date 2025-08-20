(function ($, window, document) {

    $(function () {
    });

    $($("#AreaID", "#formAdicionarAprovador")).on("change", function () {
        $("#CargoID", "#formAdicionarAprovador").prop("disabled", !verificaValor(this.value));

        if (!verificaValor(this.value)) {
            $("#CargoID", "#formAdicionarAprovador").empty();
            $("#CargoID", "#formAdicionarAprovador").select2("val", "");
        }
        else {
            $.get(window.contentRoot + "DiariaAlcadaAprovacao/ObterCargosPorAreaSelect2", { areaID: this.value }).success(function (data) {
                $("#CargoID", "#formAdicionarAprovador").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
            });
        }
    });
    $(document).on("shown.bs.modal", "#modalAdicionarAprovador", function () {
        var divAlert = $(".alert-dismissible");
        if (divAlert.length !== 0) divAlert.find("button").click();

        $("#AreaID", "#formAdicionarAprovador").select2("val", null);
        $("#CargoID", "#formAdicionarAprovador").select2("val", null);
        $("#Ordem", "#formAdicionarAprovador").val("");
    });
}(window.jQuery, window, document));

function fecharModalAdicionarAprovador() {
    aplicarConfiguracaoCss();
    $("#modalAdicionarAprovador").modal("hide");
}