(function ($, window, document) {
    $(function () {
        $("#NumeroProtocolo").mask("9999/999999-9");
        $("#CPFBeneficiario").mask("999.999.999-99");
        inicializarComponentes();
    });

    $(document).on("change", "#AutorizarTodas", function () {
        var input = $("input[name='CotacoesAutorizar']");
        input.prop("checked", $(this).is(":checked"));

        if ($(this).is(":checked"))
            input.parent().addClass("active");
        else
            input.parent().removeClass("active");
    });
    $(document).on("click", ".btnRejeitar", function () {
        var codigo = $(this).data("codigo");

        $.get(window.contentRoot + "DiariaSolicitacao/Select2QueryMotivosRejeitarEmissaoPassagem").success(function (data) {
            $("#DiariaMotivoID", "#formRejeitar").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
            $("#Codigo", "#formRejeitar").val(codigo);
            $("#Justificativa", "#formRejeitar").val("");
            limparAlertDismissible();
            rebindForm("#formRejeitar");
            $("#modalRejeitarEmissaoPassagem").modal("show");
        });
    });
    $(document).on("click", "#btnAutorizar", function () {
        var mensagem = $("input[name='CotacoesAutorizar']:checked").length > 1 ? " das cotações" : " da cotação";
        bootbox.confirm("Deseja realmente autorizar a emissão de passagem " + mensagem + "?", function (result) {
            if (result) $("#formAutorizarEmissaoPassagem").submit();
        });
    });
}(window.jQuery, window, document));

function finalizarFechandoModal() {
    $("#modalRejeitarEmissaoPassagem").modal("hide");
    aplicarConfiguracaoCss();
}