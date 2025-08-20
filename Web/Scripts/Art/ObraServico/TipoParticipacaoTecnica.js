var ETipoParticipacaoTecnica = Object.freeze({
    INDIVIDUAL: 171,
    COAUTOR: 172,
    COAUTORIA_VINCULADA: 173,
    CORRESPONSABILIDADE: 174,
    CORRESPONSABILIDADE_VINCULADA: 175,
    EQUIPE: 176,
    EQUIPE_VINCULADA: 177
});

(function ($, window, document) {
    $(function () {
        $("#ArtVinculadaID").select2({
            language: "pt-BR",
            placeholder: "Informe o Número da ART",
            allowClear: true,
            minimumInputLength: 6,
            ajax: {
                url: window.contentRoot + "ArtObraServico/Select2QueryArts",
                dataType: "json",
                delay: 500,
                data: function (params) {
                    return { q: params.term, page: params.page, campoFiltro: $("#ArtID").val() };
                },
                processResults: function (data, page) {
                    return { results: data };
                },
                cache: true
            }
        });
        $("#ExisteVinculo").bootstrapSwitch();
        $("#TipoParticipacaoTecnicaValorID").trigger("change");
    });

    $(document).on("change", "#TipoParticipacaoTecnicaValorID", function () {
        mostrarDivArtVinculo(this.value, $("#ExisteVinculo").bootstrapSwitch("state"));
    });
    $(document).on("switchChange.bootstrapSwitch", "#ExisteVinculo", function (event, state) {
        mostrarDivArtVinculo($("#TipoParticipacaoTecnicaValorID").val(), state);
    });
}(window.jQuery, window, document));

function mostrarDivArtVinculo(valor, existeVinculo) {
    switch (Number(valor)) {
        case ETipoParticipacaoTecnica.COAUTORIA_VINCULADA:
        case ETipoParticipacaoTecnica.CORRESPONSABILIDADE_VINCULADA:
        case ETipoParticipacaoTecnica.EQUIPE_VINCULADA:
            $("#divrowartvinculo").show("slow");
            $("#TipoVinculoParticipacaoTecnicaValorID").select2("val", "");
            $("#divrowartvinculotipoparticipacao").hide("slow");
            $("#NumeroArtVinculada").mask("9999999999999");
            break;
        case ETipoParticipacaoTecnica.INDIVIDUAL:
            $("#divrowExisteVinculo").show("slow");

            if (existeVinculo) {
                $("#divrowartvinculo").show("slow");
                $("#divrowartvinculotipoparticipacao").show("slow");
                $("#NumeroArtVinculada").unmask();
            } else {
                $("#NumeroArtVinculada").val("");
                $("#divrowartvinculo").hide("slow");
                $("#divrowartvinculotipoparticipacao").hide("slow");
            }
            break;
        default:
            $("#TipoVinculoParticipacaoTecnicaValorID").select2("val", "");
            $("#NumeroArtVinculada").val("");
            $("#NumeroArtVinculada").mask("9999999999999");
            $("#divrowartvinculo").hide("slow");
            $("#ExisteVinculo").bootstrapSwitch("state", false);
            $("#divrowartvinculotipoparticipacao").hide("slow");
            break;
    }
}