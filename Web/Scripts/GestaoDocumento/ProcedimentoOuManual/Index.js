(function ($, window, document) {
    $(document).on("click", ".btnCancelarAcessoRapido, .btnMarcarAcessoRapido", function () {
        if ($(this).hasClass("disabled")) return;

        var mensagemConfirmacao = $(this).data("mensagemconfirmacao");
        var btnSubmit = $("#" + $(this).data("idbtnsubmit"));

        bootbox.confirm(mensagemConfirmacao, function (result) {
            if (result) btnSubmit.click();
        });
    });
}(window.jQuery, window, document));

function finalizarAndamento() {
    $("#Descricao", "#frmAndamento").val("");
    finalizarFechandoModal("andamento-modal");
}
function finalizarFechandoModal(modal) {
    $("#" + modal).modal("hide");
    aplicarConfiguracaoCss();
}

function finalizarCadastroCartorio() {
    $("#cartorio-modal").modal("hide");
    Mensagem({
        texto: "Cartório cadastrado com sucesso!",
        tipo: "info",
        okbutton: false,
        dialog: false
    });
    obterCartorios();
}

function obterCartorios() {
    $.get(contentRoot + "DividaAtivaAdministrativa/ObterCartoriosSelec2").success(function (data) {
        $("#CartorioID", "#formInformarDataProtesto").empty()
            .select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data })
            .select2("val", "");
    });
}