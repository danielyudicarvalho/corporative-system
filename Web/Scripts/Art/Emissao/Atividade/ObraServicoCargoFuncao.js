$.validator.methods.number = function (value, element) {
    return this.optional(element) ||
        !isNaN(Globalize.parseFloat(value));
};
jQuery.extend(jQuery.validator.methods,
    {
        range: function (value, element, param) {
            //Use the Globalization plugin to parse the value
            var val = $.global.parseFloat(value);
            return this.optional(element) ||
            (val >= param[0] && val <= param[1]);
        }
    });
$(document).ready(function () {
    Globalize.culture('pt-BR');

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

    if ($("#Quantidade").length)
        $("#Quantidade").priceFormat({ allowNegative: false, prefix: '', suffix: '', limit: 14, centsLimit: 4, thousandsSeparator: '', centsSeparator: ',' });
});














