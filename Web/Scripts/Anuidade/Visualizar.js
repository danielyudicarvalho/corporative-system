(function ($, window, document) {

    $(function () {
    });

    $(document).on("click", ".confirmarComMensagem", function (e) {
        var link = $(this).attr("href");
        e.preventDefault();
        var mensagem = $(this).data("mensagem");

        bootbox.confirm(mensagem, function (result) {
            if (result) document.location.href = link;
        });
    });
    $(document).on("click", ".btnCancelarAnuidadeProfissional, .btnCancelarAnuidadeEmpresa,.btnSubmitPrescreverAnuidadeProfissional, .btnSubmitPrescreverAnuidadeEmpresa", function () {
        if ($(this).hasClass("disabled")) return;

        var mensagemConfirmacao = $(this).data("mensagemconfirmacao");
        var btnSubmit = $("#" + $(this).data("idbtnsubmit"));

        bootbox.confirm(mensagemConfirmacao, function (result) {
            if (result) btnSubmit.click();
        });
    });
}(window.jQuery, window, document));

function finalizarDivida() {
    $("#frmDividaAnuidade").each(function () {
        this.reset();
    });

    finalizarRequisicaoAjax();
    $("#divida-modal").modal("hide");
    $("#anuidadesemaberto li:eq(1) a").tab("show");
}