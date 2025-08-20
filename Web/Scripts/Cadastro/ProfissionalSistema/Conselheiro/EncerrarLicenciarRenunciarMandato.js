(function ($, window, document) {
    $(function () {
        $(".data").each(function (index, element) { configurarCalendario($(element)); });
        rebindForm($("#formEncerrarLicenciarRenunciarMandatoConselheiro"));
    });

    $(document).on("change", "#SituacaoValorID", function () {
        var divFormSituacao = $("#divFormSituacao");
        divFormSituacao.empty();

        if (!verificaValor(this.value)) return;

        $.get(window.contentRoot + "Conselheiro/CarregarFormularioEncerrarLicenciarRenunciarMandato", { situacaoValorID: this.value, deveInformarMotivoParaEncerrar: $("#DeveInformarMotivoParaEncerrar").val()}).success(function (data) {
            $("#divFormSituacao").html(data);
            $("#divFormSituacao").find("select").select2();
            $(".data").each(function (index, element) { configurarCalendario($(element)); });
            rebindForm($("#formEncerrarLicenciarRenunciarMandatoConselheiro"));
        });
    });
}(window.jQuery, window, document));