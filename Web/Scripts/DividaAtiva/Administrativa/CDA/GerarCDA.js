(function ($, document) {
    $(function () {
        $("#UsuarioAssinaturaID").select2({
            placeholder: "Selecione um funcionário do Crea-MS",
            allowClear: true,
            minimumInputLength: 3,
            language: "pt-BR",
            ajax: {
                url: contentRoot + "DividaAtivaAdministrativa/Select2QueryUsuarioFuncionarioCreaMSGerarCDA",
                dataType: "json",
                delay: 1500,
                data: function (params) { return { q: params.term, page: params.page }; },
                processResults: function (data) { return { results: data }; },
                cache: true
            }
        });
    });
}(window.jQuery, document));