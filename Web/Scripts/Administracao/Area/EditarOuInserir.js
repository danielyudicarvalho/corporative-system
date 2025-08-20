(function ($, window, document) {
    $(function () {
        $("#PermiteTarefaExterna").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
    });

    $(document).on("click", "#btnInserirRamal", function () {
        $("#Ramal", "#formModalInserirRamal").val("");
        $("#modalInserirRamal").modal("show");
    });
}(window.jQuery, window, document));

function inserirRamalFechandoModal(modal) {
    $("#" + modal).modal("hide");
    aplicarConfiguracaoCss();
}