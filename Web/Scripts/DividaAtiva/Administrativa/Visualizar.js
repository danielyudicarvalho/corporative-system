(function ($, window, document) {

    $(function () {
        $(".btnTooltip").tooltip();
    });

    $(document).on("click", "#btnApontamento", function () {
        if ($(this).hasClass("disabled")) return;

        $("#andamento-modal").modal("show");
    });
    $(document).on("click", "#btnAtualizarSituacao", function () {
        if ($(this).hasClass("disabled")) return;

        $("#modalAtualizarSituacao").modal("show");
    });
    $(document).on("show.bs.modal", "#modalAtualizarSituacao", function () {
        $("#Justificativa", "#formModalAtualizarSituacao").val("");
        $("#ProcessoMotivoID", "#formModalAtualizarSituacao").select2("val", "");

        if ($("#SituacaoValorIDAnuidade", "#formModalAtualizarSituacao").length > 0)
            $("#SituacaoValorIDAnuidade", "#formModalAtualizarSituacao").select2("val", "");

        if ($("#SituacaoValorIDAutoInfracao", "#formModalAtualizarSituacao").length > 0)
            $("#SituacaoValorIDAutoInfracao", "#formModalAtualizarSituacao").select2("val", "");

        limparAlertDismissible();
    });
    $(document).on("change", "#SituacaoValorIDAutoInfracao, #SituacaoValorIDAnuidade", function () {
        var processoMotivoSelect2 = $("#ProcessoMotivoID", "#formModalAtualizarSituacao");
        processoMotivoSelect2.empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: [] }).select2("val", "");

        var situacaoValorID = Number(this.value);
        if (verificaValor(situacaoValorID)) {
            $.get(window.contentRoot + "DividaAtivaAdministrativa/ObterMotivosPelaSituacao", { situacaoValorID: situacaoValorID }).success(function (data) {
                processoMotivoSelect2.select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
            });
        }
    });
    $(document).on("click", "#btnEnviarProcessoParaProtesto", function () {
        if ($(this).hasClass("disabled")) return;

        $("#enviarprocessoprotestomodal").modal("show");
    });
    $(document).on("show.bs.modal", "#enviarprocessoprotestomodal", function () {
        $("#DataEnvioProtesto", "#formEnviarProcessoParaProtesto").val("");

        limparAlertDismissible();
    });
    $(document).on("click", "#btnInformarDataProtesto", function () {
        if ($(this).hasClass("disabled")) return;

        $("#informardataprotestomodal").modal("show");
    });
    $(document).on("show.bs.modal", "#informardataprotestomodal", function () {
        $("#DataProtesto", "#formInformarDataProtesto").val("");

        obterCartorios();
        limparAlertDismissible();
    });
    $(document).on("show.bs.modal", "#cartorio-modal", function () {
        $("#Nome", "#frmCartorio").val("");
        limparAlertDismissible();
    });
    $(document).on("click", "#btnCartorio", function () {
        if ($(this).hasClass("disabled")) return;
        $("#cartorio-modal").modal("show");
    });
    $(document).on("click", ".btnGerar2ViaBoleto", function () {
        if ($(this).hasClass("disabled")) return;
        $("#DividaAtivaID", "#form2ViaBoleto").val($(this).data("divida-id"));
        $("#BoletoID", "#form2ViaBoleto").val($(this).data("boleto-id"));

        $("#gerar2viaboletomodal").modal("show");
    });
    $(document).on("show.bs.modal", "#gerar2viaboletomodal", function () {
        $("#DataVencimento", "#form2ViaBoleto").val("");

        limparAlertDismissible();
    });
    $(document).on("click", "#btnInformarDataPagamentoCartorio", function () {
        if ($(this).hasClass("disabled")) return;

        $("#informardatapagamentocartoriomodal").modal("show");
    });
    $(document).on("show.bs.modal", "#informardatapagamentocartoriomodal", function () {
        $("#DataPagamentoCartorio", "#formInformarDataPagamentoCartorio").val("");

        limparAlertDismissible();
    });
    $(document).on("click", "#btnGerarBoletoCobranca", function () {
        if ($(this).hasClass("disabled")) return;

        $("#DividaAtivaID", "#formBoleto").val($("#DividaAtivaID").val());
        $("#DataVencimentoBoleto", "#formBoleto").val("");
        $("#gerarboletomodal").modal("show");
    });
    $(document).on("click", "#btnCancelarPagamento, #btnCancelarCartaCobranca, #btnCancelarCDA, #btnInformarAnexoECriarVinculoDePostagemCartaCobranca, #btnInformarAnexoCDA, #btnCancelarTermoInscricao,#btnCancelarNotificacaoInscricao", function () {
        if ($(this).hasClass("disabled")) return;

        var mensagemConfirmacao = $(this).data("mensagemconfirmacao");
        var btnSubmit = $("#" + $(this).data("idbtnsubmit"));

        bootbox.confirm(mensagemConfirmacao, function (result) {
            if (result) btnSubmit.click();
        });
    });
    $(document).on("click", "#btnAtualizarInformacoesCADIN", function () {
        if ($(this).hasClass("disabled")) return;

        $("#TipoDataValorID", "#formModalAtualizarInformacoesCADIN").select2("val", "");
        $("#Data", "#formModalAtualizarInformacoesCADIN").val("");
        $("#Justificativa", "#formModalAtualizarInformacoesCADIN").val("");
        limparAlertDismissible();

        $("#modalAtualizarInformacoesCADIN").modal("show");
    });

    $(document).on("click", "#btnAlterarDataTermoInicial", function () {
        if ($(this).hasClass("disabled")) return;

        $("#DataTermoInicial", "#formModalAlterarDataTermoInicial").val("");
        $("#DataInicioJuros", "#formModalAlterarDataTermoInicial").val("");
        $("#Descricao", "#formModalAlterarDataTermoInicial").val("");
        limparAlertDismissible();

        $("#modalAlterarDataTermoInicial").modal("show");
    });


    $(document).on("change", "#DataTermoInicial", function () {

        var data = $(this).val();

        if (!verificaValor(data)) return;

        $.get(contentRoot + "DividaAtivaAdministrativa/CalcularDataInicioJuros",
            { data: data, qtdDias: $("#QtdDiasAposTermoinicialnicioJuros").val() }).success(function(retorno) {
                $("#DataInicioJuros").val(retorno);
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
    Mensagem({ texto: "Cartório cadastrado com sucesso!", tipo: "info", okbutton: false, dialog: false });
    obterCartorios();
}
function obterCartorios() {
    $.get(window.contentRoot + "DividaAtivaAdministrativa/ObterCartoriosSelec2").success(function (data) {
        $("#CartorioID", "#formInformarDataProtesto").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
    });
}