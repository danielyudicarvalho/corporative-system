(function ($, window, document) {
    $(function () {
        $("#PessoaFisicaID").select2({
            language: "pt-BR",
            minimumInputLength: 3,
            placeholder: "Digite pelo menos 3 caracteres para pesquisa, Nome ou CPF.",
            ajax: {
                url: window.contentRoot + "DiariaSolicitacao/ObterBeneficiariosSelect2Query",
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
    });
}(window.jQuery, window, document));