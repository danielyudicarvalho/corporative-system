(function ($, document) {
    $(function () {

        if ($("#ProprioDevedorVaiAssinar").length > 0 && $("#ProprioDevedorVaiAssinar").val() === "0") {
            carregaRespresentanteLegal();
        }


        $("#UsuarioPrimeiraTestemunhaID, #UsuarioSegundaTestemunhaID").select2({
            placeholder: "Selecione um usuário do sistema e-Crea",
            allowClear: true,
            minimumInputLength: 3,
            language: "pt-BR",
            ajax: {
                url: contentRoot + "DividaAtivaTermoConfissao/Select2QueryUsuarioSolicitarAssinatura",
                dataType: 'json',
                delay: 1500,
                data: function (params) { return { q: params.term, page: params.page }; },
                processResults: function (data) { return { results: data }; },
                cache: true
            }
        });
        $("#ColaboradorID").select2({
            placeholder: "Selecione um colaborador do CREA-MS",
            allowClear: true,
            minimumInputLength: 3,
            language: "pt-BR",
            ajax: {
                url: contentRoot + "DividaAtivaTermoConfissao/Select2QueryColaboradorSolicitarAssinatura",
                dataType: 'json',
                delay: 1500,
                data: function (params) { return { q: params.term, page: params.page }; },
                processResults: function (data) { return { results: data }; },
                cache: true
            }
        });
    });

    $(document).on("change", "#ProprioDevedorVaiAssinar", function () {

        $("#dvRepresentante").addClass("hide");
        $("#UsuarioRepresentanteLegalID").select2("val", "");
        $("#IdentificacaoRepresentanteLegal").val("");

        if (verificaValor(this.value) && this.value === "0") {

            $("#dvRepresentante").removeClass("hide");
            carregaRespresentanteLegal();
        }

    });

    function carregaRespresentanteLegal() {
        $("#UsuarioRepresentanteLegalID").select2({
            placeholder: "Selecione um usuário do sistema e-Crea",
            allowClear: true,
            minimumInputLength: 3,
            language: "pt-BR",
            ajax: {
                url: contentRoot + "DividaAtivaTermoConfissao/Select2QueryUsuarioSolicitarAssinatura",
                dataType: 'json',
                delay: 1500,
                data: function (params) { return { q: params.term, page: params.page }; },
                processResults: function (data) { return { results: data }; },
                cache: true
            }
        });
    }
}(window.jQuery, document));