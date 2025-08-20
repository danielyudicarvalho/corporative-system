(function ($, window, document) {

    $(function () {
        $("#UsuarioAssinaturaID").select2({
            placeholder: "Selecione um funcionário do Crea-MS",
            allowClear: true,
            minimumInputLength: 3,
            language: "pt-BR",
            ajax: {
                url: contentRoot + "AnuidadeCobranca/Select2QueryUsuarioFuncionarioCreaMSGerarNotificacaoLancamento",
                dataType: 'json',
                delay: 1500,
                data: function (params) { return { q: params.term, page: params.page }; },
                processResults: function (data) { return { results: data }; },
                cache: true
            }
        });
        $("#TextoDocumento").ckeditor();
    });
}(window.jQuery, window, document));