(function ($, window, document) {
    $(document).on("change", "#DeveHaverVotacao", function () {
        var select = $("#TipoVotacaoValorID");
        select.select2().select2("val", "");
        select.prop("disabled", Number(this.value) !== 1);
        select.select2();
    });
}(window.jQuery, window, document));

function onSuccessCarregarModalInserir() {
    $("#tituloModalInserir").html($("#TituloModal").val());

    if ($("#FinalidadeValorID").length > 0) {
        $("#formModalInserir").find("select").select2();
        $("#modalInserir button[type=submit]").show("slow");
        rebindForm("#formModalInserir");
    }
    else
        $("#modalInserir button[type=submit]").hide("slow");

    $("#modalInserir").modal("show");
}
function onSuccessCarregarModalEditar() {
    $("#tituloModalEditar").html($("#TituloModal").val());

    if ($("#FinalidadeValorID").length > 0) {
        $("#formModalEditar").find("select").select2();
        $("#modalEditar button[type=submit]").show("slow");
        rebindForm("#formModalEditar");
    }
    else
        $("#modalEditar button[type=submit]").hide("slow");

    $("#modalEditar").modal("show");
}
function finalizarInserirOuEditar() {
    inicializarComponentes();
    $("#modalBodyInserir").empty();
    $("#modalInserir").modal("hide");
    $("#modalBodyEditar").empty();
    $("#modalEditar").modal("hide");
}