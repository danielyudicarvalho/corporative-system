$.validator.methods.number = function (value, element) {
    return this.optional(element) || !isNaN(Globalize.parseFloat(value));
};
$.extend(jQuery.validator.methods, {
    range: function (value, element, param) {
        var val = $.global.parseFloat(value);
        return this.optional(element) || (val >= param[0] && val <= param[1]);
    }
});

document.addEventListener("DOMContentLoaded", function (event) {
    Globalize.culture("pt-BR");
    $("#CustoObraValorContrato").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 14, centsLimit: 2, thousandsSeparator: ".", centsSeparator: "," });
    $("#NumeroContrato").trigger("change");
    $("#TipoObraServicoArtID").select2({
        language: "pt-BR",
        placeholder: "Pesquise informando o Grupo, Subgrupo, Obra/Serviço ou o Complemento",
        allowClear: true,
        minimumInputLength: 3,
        ajax: {
            url: contentRoot + "Art/ObterGrupoSubGrupoObraServicoComplementoAtividade",
            dataType: "json",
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

    $(document).on("change", "#NumeroContrato", function () {
        var labelValor = $(".labelCustoObraValorContrato");

        if (verificaValor(this.value))
            labelValor.text("Custo da Obra*:");
        else
            labelValor.text("Valor do Contrato*:");
    });
    $(document).on("click", "#btnSalvarComplementarSubstituicao", function() {
        $("#formArtComplementar").submit();
    });

    if ($("#Quantidade").length)
        $("#Quantidade").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 14, centsLimit: 4, thousandsSeparator: "", centsSeparator: "," });

    aplicarCSSModal();
});