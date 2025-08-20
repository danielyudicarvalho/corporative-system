var ESituacaoPenalidade = Object.freeze({ Arquivamento: 585, Nulidade: 734, DECLARAR_SE_IMPEDIDO: 735, DILIGÊNCIA: 279 });

(function ($, window, document) {
    $(function () {
        $("#Fundamentacao, #JustificativaPenalidade").ckeditor({ width: "100%", height: 200 });
    });

    $(document).on("change", "#SituacaoPenalidadeValorID", function () {
        var divMotivo = $("#divMotivoPenalidade");
        var motivoPenalidadeID = $("#MotivoPenalidadeID");
        motivoPenalidadeID.empty();
        var divJustificativa = $("#divJustificativaPenalidade");
        var justificativa = $("#JustificativaPenalidade");
        var divFundamentacaoSugestaoVoto = $("#divFundamentacaoSugestaoVoto");
        var fundamentacao = $("#Fundamentacao");
        var sugestaoVoto = $("#SugestaoVoto");

        switch (Number(this.value)) {
            case ESituacaoPenalidade.Nulidade:
            case ESituacaoPenalidade.Arquivamento:
                divMotivo.show("slow");
                divJustificativa.hide("slow");
                justificativa.val("");
                divFundamentacaoSugestaoVoto.show("slow");

                $.get(window.contentRoot + "ProcessoAutoInfracao/Select2MotivosPorSituacaoProcessoAIJulgamentoRelator", { situacao: this.value }).success(function (data) {
                    motivoPenalidadeID.select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
                });
                break;
            case ESituacaoPenalidade.DECLARAR_SE_IMPEDIDO:
            case ESituacaoPenalidade.DILIGÊNCIA:
                divJustificativa.show("slow");
                motivoPenalidadeID.select2("val", "");
                divMotivo.hide("slow");
                divFundamentacaoSugestaoVoto.hide("slow");
                fundamentacao.val("");
                sugestaoVoto.val("");
                break;
            default:
                motivoPenalidadeID.select2("val", "");
                divMotivo.hide("slow");
                divJustificativa.hide("slow");
                justificativa.val("");
                divFundamentacaoSugestaoVoto.show("slow");
                break;
        }
    });
    $(document).on("click", "#btnSalvarEnviandoParaRelato", function () {
        $("#EnviandoParaRelato").val(true);
        $("#formInstruirProcessoAI").submit();
    });
}(window.jQuery, window, document));