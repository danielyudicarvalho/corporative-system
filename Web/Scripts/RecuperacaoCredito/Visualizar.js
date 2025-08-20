(function ($, window, document) {
    $(function () {
        $(".btnTooltip").tooltip();
        $(".accordionfiltro").find(".collapse").collapse("hide");
    });

    $(document).on("click", "#btnCancelar, #btnGerarBoletoResidual, #btnEncaminharParaDividaAtiva", function () {
        if ($(this).hasClass("disabled")) return;

        var mensagemConfirmacao = $(this).data("mensagemconfirmacao");
        var btnSubmit = $("#" + $(this).data("idbtnsubmit"));

        bootbox.confirm(mensagemConfirmacao, function (result) {
            if (result) btnSubmit.click();
        });
    });

    $(document).on("click", ".btnGerar2ViaBoleto", function () {
        if ($(this).hasClass("disabled")) return;
        $("#RecuperacaoCreditoAnuidadeID", "#form2ViaBoleto").val($(this).data("id"));
        $("#gerar2viaboletomodal").modal("show");
    });

    $(document).on("show.bs.modal", "#gerar2viaboletomodal", function () {
        $("#DataVencimentoBoleto", "#form2ViaBoleto").val("");

        limparAlertDismissible();
    });

}(window.jQuery, window, document));

function finalizarFechandoModalSegundaVia() {
    $("#gerar2viaboletomodal").modal("hide");
    aplicarConfiguracaoCss();
}