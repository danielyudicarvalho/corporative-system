function limparCampos() {
    // class dos select
    $('.select2-hidden-accessible').each(function () {
        $(this).select2("val", "");
    });
    if ($("#Quantidade").length)
        $("#Quantidade").val('');

    if ($("#AtividadeTecnicaArtID").length)
        $("#AtividadeTecnicaArtID").val('0');
}

function fecharModalAtividade() {
    $("#atividade-modal").modal("hide");
}

function mensagenErro(xhr) {
    bootbox.alert(xhr.responseText);
}

$(document).on("click", ".editarAtividade", function (e) {
    e.preventDefault();
    var art = $(this).data("id");
    var atividade = $(this).data("atividade");

    $.get(contentRoot + "Art/CarregarAtividadeEdicao",
        { artID: art, atividadeID: atividade },
        function (data) {
            $("#dvAtividade").empty().html(data);
            carregar();
        });
});
$(document).on("click", ".ajudaAtividade", function () {

    var atividade = $("#AtividadeArtID").val();

    if (atividade === "") {
        bootbox.alert("Selecione uma atividade para obter ajuda!");
        return;
    }
    $.get(contentRoot + "Art/ObterAjudaAtividade", { atividadeArtID: atividade },
        function (data) {
            bootbox.alert({
                title: "Ajuda",
                message: data });
        });
});



function carregar() {

    if ($("#NivelOperacaoArtID").length)
        $("#NivelOperacaoArtID").select2();

    if ($("#AtividadeArtID").length)
        $("#AtividadeArtID").select2();

    if ($("#UnidadeMedidaAtividadeArtID").length)
        $("#UnidadeMedidaAtividadeArtID").select2();

    if ($("#Quantidade").length)
        $("#Quantidade").priceFormat({ allowNegative: false, prefix: '', suffix: '', limit: 14, centsLimit: 4, thousandsSeparator: '', centsSeparator: ',' });

    if ($("#TipoArtValorID").val() === "195") {
        $("#TipoObraServicoArtID").select2({
            language: "pt-BR",
            placeholder: "Digite pelo menos 3 caracteres do Grupo ou Subgrupo ou Obra/Serviço e/ou Complemento",
            allowClear: true,
            minimumInputLength: 3,
            ajax: {
                url: contentRoot + "Art/ObterGrupoSubGrupoObraServicoComplementoAtividade",
                dataType: 'json',
                delay: 500,
                data: function (params) {
                    return { q: params.term, page: params.page };
                },
                processResults: function (data, page) {
                    return { results: data };
                },
                cache: true
            }
        });
    } else if ($("#TipoObraServicoArtID").length)
        $("#TipoObraServicoArtID").select2();



    rebindForm("#frmAtividade");
}