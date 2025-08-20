$(document).on("change", "#AtividadeArtID", function () {

    var select = $("#TipoObraServicoArtID");
    select.empty();
    select.select2("val", "");

    if (!verificaValor(this.value))
        return;

    $.get(window.contentRoot + "Art/ObterObraServicoPorAtividadeETipoArt", { atividadeArtID: this.value, tipoArt: $("#TipoArtValorID").val() }).success(function (data) {
        select.select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
    });
});