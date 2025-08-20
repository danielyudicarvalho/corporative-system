$.validator.methods.number = function (value, element) {
    return this.optional(element) || !isNaN(Globalize.parseFloat(value));
};
$.extend(jQuery.validator.methods, {
    range: function (value, element, param) {
        var val = $.global.parseFloat(value);
        return this.optional(element) || (val >= param[0] && val <= param[1]);
    }
});

var ETipoExecucao = Object.freeze({
    Obra: 407
});
var EFiltroPesquisaART = Object.freeze({
    Legado: 2
});

(function ($, window, document) {
    $(function () {
        Globalize.culture("pt-BR");
        $(".btn").tooltip();
        $(".badge").tooltip();
    });

    $(document).on("click", ".btnExcluirResponsavelConfirm", function () {
        var responsavelID = this.id.replace("btnExcluirResponsavelConfirm", "");
        if (!verificaValor(responsavelID)) return;

        bootbox.confirm("Atenção! Todas informações vinculadas a esse responsável nessa ficha de visita serão apagados. Deseja remover o responsável <b>" + $("#responsavelNome" + responsavelID).val() + "</b>?", function (result) {
            if (result) $("#btnExcluirResponsavelHide" + responsavelID).click();
        });
    });
    $(document).on("click", ".btnExcluirAtividadeConfirm", function () {
        var atividadeID = this.id.replace("btnExcluirAtividadeConfirm", "");
        if (!verificaValor(atividadeID)) return;

        bootbox.confirm("Atenção! Todas as informações vinculadas a essa atividade serão apagadas! Deseja remover a atividade <b>" + $("#atividadeDescricao" + atividadeID).val() + "</b>?", function (result) {
            if (result) $("#btnExcluirAtividadeHide" + atividadeID).click();
        });
    });
    $(document).on("click", ".btnExibirOcultarTODASInformacoesAtividades", function () {
        if ($(".trTodasAtividades").hasClass("collapse in")) {
            $(".trTodasAtividades").collapse("hide");
        } else {
            $(".trTodasAtividades").collapse("show");
        }
    });
    $(document).on("click", ".btnLimparResultadoModal", function () {
        $("#resultadoModal, #divresultadopesquisaartatividade").empty();
    });
    $(document).on("change", "#TipoExecucaoValorID", function () {
        var selected = $(this).val();

        if (!verificaValor(selected)) {
            $("#NumeroPavimentos").val("");
            $("#divModalAtividadeNumeroPavimentos").hide();
            return;
        }

        if (Number(selected) === ETipoExecucao.Obra) {
            $("#divModalAtividadeNumeroPavimentos").show();
        } else {
            $("#NumeroPavimentos").val("");
            $("#divModalAtividadeNumeroPavimentos").hide();
        }
    });
    $(document).on("change", "#FiltroPesquisaArt", function () {
        var selected = $(this).val();
        if (!verificaValor(selected)) return;

        $("#NumeroART").val("");
        if (Number(selected) === EFiltroPesquisaART.Legado) {
            $("#NumeroART").unmask();
            $("#MunicipioObraServicoID").select2("val", "");
            $("#MunicipioObraServicoID").parents(".col-md-4:first").hide("slow");
        } else {
            $("#NumeroART").mask("13?99999999999");
            $("#MunicipioObraServicoID").parents(".col-md-4:first").show("slow");
        }
    });
    $(document).on("change", "#IrregularidadeFiscalizadaID", function () {
        $("#ObservacaoAutoInfracao").val("");

        var divTextPadraoObservacaoAutoInfracao = $("#divTextPadraoObservacaoAutoInfracao");
        divTextPadraoObservacaoAutoInfracao.empty();

        var divInputObservacaoAutoInfracao = $("#divInputObservacaoAutoInfracao");
        divInputObservacaoAutoInfracao.hide("slow");

        if (!verificaValor(this.value)) return;

        $.get(window.contentRoot + "FichaVisita/CarregarTextoPadraoIrregularidadeAtividade", { atividadeResponsavelFichaVisitaID: $("#AtividadeResponsavelFichaVisitaID", "#formModal").val(), irregularidadeFiscalizadaID: this.value }).success(function (data) {
            if (verificaValor(data)) {
                divTextPadraoObservacaoAutoInfracao.html(data);
                return;
            }

            divInputObservacaoAutoInfracao.show("slow");
        });
    });
}(window.jQuery, window, document));

function carregaModalPesquisaArt() {
    $("#CnpjEmpresaContratada").mask("99.999.999/9999-99");
    $("#CpfProfissional").mask("999.999.999-99");
    $("#CEPObraServico").mask("99.999-999");
    $(".data").each(function (index, element) {
        configurarCalendario($(element));
    });

    $("#CpfCnpjContratante").on("blur", function () {
        var valor = this.value.replace(/\D/g, "");
        switch (valor.length) {
            case 11:
                this.value = FormatarCpf(valor);
                break;
            case 14:
                this.value = FormatarCnpj(valor);
                break;
            default:
                this.value = valor;
                break;
        }
    });
    carregaModal();
}
function carregaModal() {
    $("#modal").modal("show");

    var $form = $("#formModal");
    $form.unbind();
    $form.data("validator", null);
    $.validator.unobtrusive.parse(document);
    $form.validate($form.data("unobtrusiveValidation").options);
    $("#modal").find("select").select2();
    $(".decimal").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 16, centsLimit: 2, thousandsSeparator: "", centsSeparator: "," });
}
function fecharModal() {
    $(".btn").tooltip();
    $(".badge").tooltip();
    $("#modal").modal("hide");
}
function successModalPesquisar() {
    $(".btn").tooltip();
    $(".badge").tooltip();
}
function successModalAdicionarArtAtividade() {
    Mensagem({ title: "Operação realizada com sucesso!", tipo: "sucesso", divPai: "divModalBodyIncluirArtRrtAtividade" });
    $("#NumerosArtRrt", "#formModal").val("");
    $(".btn").tooltip();
    $(".badge").tooltip();
}
function onCompleteFinalizarAcao() {
    $(".btn").tooltip();
    $(".badge").tooltip();
    finalizarRequisicaoAjax();

    if ($(".btnExcluirResponsavelConfirm").length <= 0)
        $("#divBotoesResponsavel").show("slow");
    else
        $("#divBotoesResponsavel").hide("slow");
}
function prepararModalExcluirIrregularidadeOuArt() {
    $("#modal").modal("show");
}
function bindForm(form) {
    var $form = verificaValor(form) ? $("#" + form) : $("#formSalvar");
    $form.unbind();
    $form.data("validator", null);
    $.validator.unobtrusive.parse(document);
    // Re add validation with changes
    $form.validate($form.data("unobtrusiveValidation").options);
}
function sucessoModalEndereco() {
    $("#Cep").mask("99.999-999");
    $("#modalEnderecoResponsavel").modal("show");
    $("#EhCaixaPostal").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });

    if ($("#frmPesquisaEnderecoResponavel").length)
        bindForm("frmPesquisaEnderecoResponavel");
    if (verificaValor($("#Cep").val())) prepararModalEndereco();

    $(document).on("switchChange.bootstrapSwitch", "#EhCaixaPostal", function () {
        liberarCep();
    });
}
function prepararModalEndereco() {
    $("#btnLiberarCep").removeClass("hide");
    $("#Cep").prop("readonly", true);
    $("#btnPesquisarCep").prop("disabled", true);
    $("#dvEndereco").find("select").select2();
    $(".decimal").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 4, centsLimit: 2, thousandsSeparator: "", centsSeparator: "," });
    $("#btnsalvarendereco").removeClass("hide");

    if ($("#frmEnderecoResponsavel").length)
        bindForm("frmEnderecoResponsavel");

    $(document).on("click", "#btnLiberarCep", function () {
        liberarCep();
    });

    $("#frmEnderecoResponsavel").find(".field-validation-error").text("");
}
function liberarCep() {
    $("#Cep").val("");
    $("#dvEndereco").empty();
    $("#btnLiberarCep").addClass("hide");
    $("#Cep").prop("readonly", false);
    $("#btnPesquisarCep").prop("disabled", false);
    $("#btnsalvarendereco").addClass("hide");
}