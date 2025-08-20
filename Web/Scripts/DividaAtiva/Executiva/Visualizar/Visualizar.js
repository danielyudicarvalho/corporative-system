(function ($, window, document) {

    $.validator.methods.number = function (value, element) {
        return this.optional(element) ||
            !isNaN(Globalize.parseFloat(value));
    };
    jQuery.extend(jQuery.validator.methods, {
        range: function (value, element, param) {
            //Use the Globalization plugin to parse the value
            var val = $.global.parseFloat(value);
            return this.optional(element) || (val >= param[0] && val <= param[1]);
        }
    });

    $(function () {
        $(".btnTooltip").tooltip();
        $("#ValorPago").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 18, centsLimit: 2, thousandsSeparator: "", centsSeparator: "," });
    });

    //$(document).on("click", "#btnInformarDados", function () {
    //    if ($(this).hasClass("disabled")) return;

    //    $("#NumeroProcessoJudicial", "#formInformarDados").val("");
    //    $("#DataDistribuicao", "#formInformarDados").val("");
    //    $("#DataPeticao", "#formInformarDados").val("");
    //    $("#OrgaoJulgadorID", "#formInformarDados").select2("val", "");

    //    $("#modal-dados-execucao-fiscal").modal("show");
    //});
    $(document).on("click", "#btnInformarQuitacao", function () {
        if ($(this).hasClass("disabled")) return;

        $("#ValorPago", "#formInformarQuitacao").val("");
        $("#DataPagamento", "#formInformarQuitacao").val("");

        $("#modal-quitacao-execucao-fiscal").modal("show");
    });

    $(document).on("click", "#btnAlterarSituacao", function () {

        if ($(this).hasClass("disabled")) return;

        $("#Justificativa", "#formAlterarSituacao").val("");

        $("#modal-alterar-situacao").modal("show");
    });


    $(document).on("show.bs.modal", "#modal-dados-execucao-fiscal", function () {
        limparAlertDismissible();
        //carregarForo();
    });
    $(document).on("show.bs.modal", "#orgao-modal", function () {
        $("#Descricao", "#frmOrgao").val("");
        limparAlertDismissible();
    });
    $(document).on("click", ".cancelarAcompanhamento", function (e) {
        e.preventDefault();

        $("#DividaAtivaCobrancaExecucaoFiscalID", "#formCancelarAcompanhamento").val($(this).data("execucao-id"));
        $("#DividaAtivaExecucaoFiscalAcompanhamentoID", "#formCancelarAcompanhamento").val($(this).data("acompanhamento-id"));
        $("#Justificativa", "#formCancelarAcompanhamento").val("");

        $("#modal-cancelar-acompanhamento").modal("show");
    });
    $(document).on("click", "#btnOrgao", function () {
        if ($(this).hasClass("disabled")) return;
        $("#orgao-modal").modal("show");
    });
    $(document).on("click", ".btnVisualizarMemoriaCalculo", function () {
        var data = $(this).data("data");
        var valorOriginal = $(this).data("valororiginal");
        var valorAtualizado = $(this).data("valoratualizado");
        var calculo = $(this).data("calculo");

        $("#dataMemoriaCalculoVisualizar").html(data);
        $("#valorOriginalMemoriaCalculoVisualizar").html(valorOriginal);
        $("#valorAtualizadoMemoriaCalculoVisualizar").html(valorAtualizado);
        $("#calculoMemoriaCalculoVisualizar").html(calculo);
        $("#modalVisualizarMemoriaCalculoFaseExecutiva").modal("show");
    });

    $(document).on("click", ".btnGerar2ViaBoleto", function () {
        if ($(this).hasClass("disabled")) return;
        $("#DividaAtivaCobrancaExecucaoFiscalID", "#form2ViaBoleto").val($(this).data("divida-id"));
        $("#BoletoID", "#form2ViaBoleto").val($(this).data("boleto-id"));

        configurarCalendarioComLimiteDataInicial($("#DataVencimento", "#form2ViaBoleto"), new Date());
        rebindForm($("#form2ViaBoleto"));

        $("#gerar2viaboletomodal").modal("show");
    });
    $(document).on("show.bs.modal", "#gerar2viaboletomodal", function () {
        $("#DataVencimento", "#form2ViaBoleto").val("");

        limparAlertDismissible();
    });

    $(document).on("click", ".btnGerarBoleto", function () {
        if ($(this).hasClass("disabled")) return;
        $("#DividaAtivaCobrancaExecucaoFiscalID", "#formBoleto").val($(this).data("divida-id"));
        configurarCalendarioComLimiteDataInicial($("#DataVencimento", "#formBoleto"), new Date());
        rebindForm($("#formBoleto"));
        $("#gerarboletomodal").modal("show");
    });
    $(document).on("show.bs.modal", "#gerarboletomodal", function () {
        $("#DataVencimento", "#formBoleto").val("");

        limparAlertDismissible();
    });

    $(document).on("click", ".btnGerarBoletoHonorario", function () {
        if ($(this).hasClass("disabled")) return;

        configurarCalendarioComLimiteDataInicial($("#DataVencimento", "#formBoletoHonorario"), new Date());
        $("#DividaAtivaCobrancaExecucaoFiscalID", "#formBoletoHonorario").val($(this).data("divida-id"));

        configurarCalendarioComLimiteDataInicial($("#DataVencimento", "#formBoletoHonorario"), new Date());
        rebindForm($("#formBoletoHonorario"));

        $("#gerarboletomodalHonorario").modal("show");
    });
    $(document).on("show.bs.modal", "#gerarboletomodalHonorario", function () {
        $("#DataVencimento", "#formBoletoHonorario").val("");

        limparAlertDismissible();
    });



    $(document).on("click", "#btnCancelarPagamento", function () {
        if ($(this).hasClass("disabled")) return;

        var mensagemConfirmacao = $(this).data("mensagemconfirmacao");
        var btnSubmit = $("#" + $(this).data("idbtnsubmit"));

        bootbox.confirm(mensagemConfirmacao, function (result) {
            if (result) btnSubmit.click();
        });
    });
}(window.jQuery, window, document));

function finalizarInformarDados() {
    $("#modal-dados-execucao-fiscal").modal("hide");
}
function finalizarInformarQuitacao() {
    $("#modal-quitacao-execucao-fiscal").modal("hide");
}
function finalizarCadastroOrgaoJulgador() {
    $("#orgao-modal").modal("hide");
    Mensagem({
        texto: "Foro cadastrado com sucesso!",
        tipo: "info",
        okbutton: false,
        dialog: false
    });

    carregarForo();
}
function carregarForo() {
    $.get(contentRoot + "DividaAtivaExecutiva/ObterOrgaosJulgadoresSelec2").success(function (data) {
        $("#OrgaoJulgadorID").empty()
            .select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data })
            .select2("val", "");
    });
}
function finalizarCancelarAcompanhamento() {
    $("#modal-cancelar-acompanhamento").modal("hide");
}
function finalizarGerar2ViaBoleto() {
    $("#gerar2viaboletomodal").modal("hide");
}

function finalizarGerarBoletoHonorario() {
    $("#gerarboletomodalHonorario").modal("hide");
}

function finalizarGerarBoleto() {
    $("#gerarboletomodal").modal("hide");
}

function finalizarAlteararSituacao() {
    $("#modal-alterar-situacao").modal("hide");
}

function finalizarCarregamentoDadosExecucao() {
    $("#modal-dados-execucao-fiscal").modal("show");
    configurarCalendario($("#DataDistribuicao"));
    configurarCalendario($("#DataPeticao"));
    rebindForm("#formInformarDados");
}