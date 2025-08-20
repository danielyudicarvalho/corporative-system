var ESituacaoPenalidade = Object.freeze({ Arquivamento: 585, Nulidade: 734, DECLARAR_SE_IMPEDIDO: 735, DILIGÊNCIA: 279 });

(function ($, window, document) {
    $(function () {
        $("#Fundamentacao, #Justificativa").ckeditor({ width: "100%", height: 200 });
    });

    $(document).on("change", "#SituacaoPenalidadeValorID", function () {
        exibirVotoRelato(this.value);
        exibirJustificativaRelato(this.value);
        exibirProcessoMotivoRelato(this.value);
    });
    $(document).on("click", "#btnSalvarRelatoEnviarParaJulgamento", function () {
        $("#EnviandoParaJulgamento").val(true);
        $("#formRelatarJulgamento").submit();
    });
}(window.jQuery, window, document));

function exibirJustificativaRelato(situacaoValorID) {
    if (verificaValor(situacaoValorID) && (Number(situacaoValorID) === ESituacaoPenalidade.DECLARAR_SE_IMPEDIDO || Number(situacaoValorID) === ESituacaoPenalidade.DILIGÊNCIA))
        $("#divJustificativa").show("slow");
    else {
        $("#Justificativa", "#formRelatarJulgamento").val("");
        $("#divJustificativa").hide("slow");
    }
}
function exibirVotoRelato(situacaoValorID) {
    if (!verificaValor(situacaoValorID) || (Number(situacaoValorID) !== ESituacaoPenalidade.DECLARAR_SE_IMPEDIDO && Number(situacaoValorID) !== ESituacaoPenalidade.DILIGÊNCIA))
        $("#divVoto").show("slow");
    else {
        $("#Voto, #Fundamentacao", "#formRelatarJulgamento").val("");
        $("#divVoto").hide("slow");
    }
}
function exibirProcessoMotivoRelato(situacaoValorID) {
    if (verificaValor(situacaoValorID) && (Number(situacaoValorID) === ESituacaoPenalidade.Nulidade || Number(situacaoValorID) === ESituacaoPenalidade.Arquivamento)) {
        $.get(window.contentRoot + "ProcessoAutoInfracao/Select2MotivosPorSituacaoProcessoAIJulgamentoRelator", { situacao: situacaoValorID }).success(function (data) {
            $("#ProcessoMotivoID", "#formRelatarJulgamento").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
        });

        $("#divProcessoMotivo").show("slow");
    }
    else {
        $("#ProcessoMotivoID", "#formRelatarJulgamento").select2("val", "");
        $("#divProcessoMotivo").hide("slow");
    }
}