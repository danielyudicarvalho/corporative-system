(function ($, window, document) {

    $(function () {
        $(".btnTooltip").tooltip();
        $(".accordionfiltro").find(".collapse").collapse("hide");
    });

    $(document).on("click", ".visualizarDocumento", function () {
        var tituloDocumento = $(this).data("titulo");
        var numeroOficio = $(this).data("numerooficio");
        if (verificaValor(numeroOficio))
            tituloDocumento += " <strong>" + numeroOficio + "</strong>";

        $("#tituloDocumento").empty().append(tituloDocumento);
        $("#textoDocumento").empty().append($(this).data("texto"));
        $("#modalVisualizarDocumento").modal("show");
    });
    $(document).on("click", "#btnArquivar", function () {
        if ($(this).hasClass("disabled")) return;

        $("#modalArquivar").modal("show");
    });
    $(document).on("show.bs.modal", "#modalArquivar", function () {
        $("#AnuidadeCobrancaID", "#formModalArquivar").val($("#AnuidadeCobrancaID").val());
        $("#Justificativa", "#formModalArquivar").val("");

        $.get(contentRoot + "AnuidadeCobranca/ObterMotivosArquivar", { situacaoProcessoAdministrativo: $("#SituacaoValorID").val() }).done(function (data) {
            $("#ProcessoMotivoID", "#formModalArquivar").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data, dropdownParent: $("#modalArquivar") });
            $("#ProcessoMotivoID", "#formModalArquivar").val(null).trigger("change");
        });
    });
}(window.jQuery, window, document));

function finalizarArquivar() {
    $("#modalArquivar").modal("hide");
    ativarPopoverTooltipConfirmModal();
}