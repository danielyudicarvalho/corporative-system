$.validator.methods.number = function (value, element) {
    return this.optional(element) ||
        !isNaN(Globalize.parseFloat(value));
};
$.extend(jQuery.validator.methods, {
    range: function (value, element, param) {
        //Use the Globalization plugin to parse the value
        var val = $.global.parseFloat(value);
        return this.optional(element) || (val >= param[0] && val <= param[1]);
    }
});

document.addEventListener("DOMContentLoaded", function (event) {
    Globalize.culture('pt-BR');
    $("#Valor, #ValorDesconto, #ValorDesconto, #ValorJuros, #ValorJurosAPagar, #ValorMulta").priceFormat({ allowNegative: false, prefix: '', suffix: '', limit: 14, centsLimit: 2, thousandsSeparator: '', centsSeparator: ',' });
    $("#PessoaID").select2({
        language: "pt-BR",
        
        placeholder: "Informe a Pessoa",
        allowClear: true,
        minimumInputLength: 3,
        ajax: {
            url: contentRoot + "TitulosReceber/Select2QueryPessoa",
            dataType: 'json',
            delay: 500,
            data: function (params) {
                return {
                    q: params.term,
                    page: params.page
                };
            },
            processResults: function (data, page) {
                return {
                    results: data
                };
            },
            cache: true
        }
    });
    $("#CreditoPlanoContasContabilID").select2({
        language: "pt-BR",
        
        placeholder: "Informe a Conta Contábil de Crédito",
        allowClear: true,
        minimumInputLength: 3,
        ajax: {
            url: contentRoot + "TitulosReceber/Select2QueryPlanoContasContabil",
            dataType: 'json',
            delay: 500,
            data: function (params) {
                return {
                    q: params.term,
                    page: params.page
                };
            },
            processResults: function (data, page) {
                return {
                    results: data
                };
            },
            cache: true
        }
    });
    $("#DebitoPlanoContasContabilID").select2({
        language: "pt-BR",
        
        placeholder: "Informe a Conta Contábil de Débito",
        allowClear: true,
        minimumInputLength: 3,
        ajax: {
            url: contentRoot + "TitulosReceber/Select2QueryPlanoContasContabil",
            dataType: 'json',
            delay: 500,
            data: function (params) {
                return {
                    q: params.term,
                    page: params.page
                };
            },
            processResults: function (data, page) {
                return {
                    results: data
                };
            },
            cache: true
        }
    });
    $("#NaturezaFinanceiraID").select2({
        language: "pt-BR",
        
        placeholder: "Informe a Natureza Financeira",
        allowClear: true,
        minimumInputLength: 3,
        ajax: {
            url: contentRoot + "TitulosReceber/Select2QueryNaturezaFinanceira",
            dataType: 'json',
            delay: 500,
            data: function (params) {
                return {
                    q: params.term,
                    page: params.page
                };
            },
            processResults: function (data, page) {
                return {
                    results: data
                };
            },
            cache: true
        }
    });
});