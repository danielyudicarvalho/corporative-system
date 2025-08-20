(function ($, window, document) {
    $(function () {
        $(".btnTooltip").tooltip();
    });

    $(document).on("click", "#btnCancelar, #btnRescindir", function () {
        if ($(this).hasClass("disabled")) return;

        var mensagemConfirmacao = $(this).data("mensagemconfirmacao");
        var btnSubmit = $("#" + $(this).data("idbtnsubmit"));

        bootbox.confirm(mensagemConfirmacao, function (result) {
            if (result) btnSubmit.click();
        });
    });

    $(document).on("click", ".btnGerar2ViaBoleto", function () {
        if ($(this).hasClass("disabled")) return;
        $("#DividaAtivaTermoConfissaoID", "#form2ViaBoleto").val($(this).data("id"));
        $("#Numero", "#form2ViaBoleto").val($(this).data("numero"));

        $("#gerar2viaboletomodal").modal("show");
    });
    $(document).on("show.bs.modal", "#gerar2viaboletomodal", function () {
        $("#DataVencimento", "#form2ViaBoleto").val("");

        limparAlertDismissible();
    });

}(window.jQuery, window, document));

function finalizarGerar2ViaBoleto() {
    $("#gerar2viaboletomodal").modal("hide");
}