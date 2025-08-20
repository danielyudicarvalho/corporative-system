(function ($, window, document) {
    $(function () {
        $(".testemunha, #UsuarioPFRepresentanteLegalID").select2({
            language: "pt-BR",
            minimumInputLength: 3,
            placeholder: "Digite pelo menos 3 caracteres para pesquisa, Nome ou CPF ou e-mail.",
            ajax: {
                url: contentRoot + "RecuperacaoCredito/ObterUsuariosPorNomeCpfEmailSelect2",
                dataType: "json",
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
}(window.jQuery, window, document));