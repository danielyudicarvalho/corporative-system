(function ($, window, document) {
    $(function () {
        $("#TipoObraServicoArtID").select2({
            language: "pt-BR",
            placeholder: "Digite pelo menos 3 caracteres da Obra/Serviço e/ou Complemento",
            allowClear: true,
            minimumInputLength: 3,
            ajax: {
                url: contentRoot + "TipoObraServicoArt/ObterObraServicoOuComplementoTOSVigenteDeParaSelect2",
                dataType: "json",
                delay: 500,
                data: function (params) {
                    return { q: params.term, page: params.page, campoFiltro: $("#GrupoID").select2("val") };
                },
                processResults: function (data, page) {
                    return { results: data };
                },
                cache: true
            }
        });
        $("#NovoTipoObraServicoArtID").select2({
            language: "pt-BR",
            placeholder: "Digite pelo menos 3 caracteres da nova Obra/Serviço e/ou Complemento",
            allowClear: true,
            minimumInputLength: 3,
            ajax: {
                url: contentRoot + "TipoObraServicoArt/ObterNovaObraServicoOuComplementoTOSDeParaSelect2",
                dataType: "json",
                delay: 500,
                data: function (params) {
                    return { q: params.term, page: params.page, campoFiltro: $("#NovoGrupoID").select2("val") };
                },
                processResults: function (data, page) {
                    return { results: data };
                },
                cache: true
            }
        });
    });

    $(document).on("change", "#GrupoPaiID", function () {
        $("#GrupoID").prop("disabled", !verificaValor(this.value));

        if (verificaValor(this.value)) {
            $.get(contentRoot + "TipoObraServicoArt/ObterSubGrupoTOSVigenteDeParaSelect2", { grupoArtID: this.value }, function (data) {
                $("#GrupoID").select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
            });
        }
        else 
            $("#GrupoID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true }).select2("val", "");
    });
    $(document).on("change", "#GrupoID", function () {
        $("#TipoObraServicoArtID").select2("val", "");
        $("#TipoObraServicoArtID").prop("disabled", !verificaValor(this.value));
    });
    $(document).on("change", "#NovoGrupoPaiID", function () {
        $("#FoiRealizadoDexPara").select2("val", "");
        $("#FoiRealizadoDexPara").prop("disabled", verificaValor(this.value));
        $("#NovoGrupoID").prop("disabled", !verificaValor(this.value));

        if (verificaValor(this.value)) {
            $.get(contentRoot + "TipoObraServicoArt/ObterNovoSubGrupoTOSDeParaSelect2", { grupoArtID: this.value }, function (data) {
                $("#NovoGrupoID").select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
            });
        }
        else
            $("#NovoGrupoID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true }).select2("val", "");
    });
    $(document).on("change", "#NovoGrupoID", function () {
        $("#NovoTipoObraServicoArtID").select2("val", "");
        $("#NovoTipoObraServicoArtID").prop("disabled", !verificaValor(this.value));
    });
    $(document).on("change", "#FoiRealizadoDexPara", function () {
        $("#JaPossuiuDexPara").select2("val", "");
        $("#JaPossuiuDexPara").prop("disabled", !verificaValor(this.value) || Number(this.value) === 1);
    });
    $(document).on("click", ".btnCancelarDePara", function () {
        var btnSubmit = $("#" + $(this).data("idbtnsubmit"));

        bootbox.confirm("Substituições de ART e o envio das ARTs contendo a o item não poderão ocorrer enquanto um novo De x Para não for realizado. Deseja realmente cancelar o De x Para? ", function (result) {
            if (result) btnSubmit.click();
        });
    });
}(window.jQuery, window, document));