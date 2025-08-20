(function ($, window, document) {

    $(function () {
        $("#NossoNumero").mask("999999999999999999");

    });

    $(document).on("submit", "#formRelatorioRetorno", function (e) {
        $("#divRelatorio").empty();

        if (verificaValor($("#FormatoImpressao", "#formRelatorioRetorno").select2("val")) && Number($("#FormatoImpressao", "#formRelatorioRetorno").select2("val")) === 1) {
            e.preventDefault();

            $("#PeriodoCadastroArquivoInicial", "#formRelatorioRetornoPdf").val($("#PeriodoCadastroArquivoInicial", "#formRelatorioRetorno").val());
            $("#PeriodoCadastroArquivoFinal", "#formRelatorioRetornoPdf").val($("#PeriodoCadastroArquivoFinal", "#formRelatorioRetorno").val());
            $("#SituacaoValorID", "#formRelatorioRetornoPdf").val($("#SituacaoValorID", "#formRelatorioRetorno").select2("val"));
            $("#NossoNumero", "#formRelatorioRetornoPdf").val($("#NossoNumero", "#formRelatorioRetorno").val());
            $("#TipoRelatorioRetornoBoleto", "#formRelatorioRetornoPdf").val($("#TipoRelatorioRetornoBoleto", "#formRelatorioRetorno").val());
            $("#FormatoImpressao", "#formRelatorioRetornoPdf").val(1); //1 - PDF;
            $("#formRelatorioRetornoPdf").submit();
            return;
        }

        setTimeout(function () { $.unblockUI(); }, 3000);
    });
    $(document).on("change", "#TipoRelatorioRetornoBoleto", function () {
        var divPeriodo = $("#divPeriodo");
        var periodoCadastroArquivoInicial = $("#PeriodoCadastroArquivoInicial");
        var periodoCadastroArquivoFinal = $("#PeriodoCadastroArquivoFinal");
        var divNossoNumero = $("#divNossoNumero");
        var nossoNumero = $("#NossoNumero");

        if (!verificaValor(this.value)) {
            divPeriodo.hide("slow");
            periodoCadastroArquivoInicial.val("");
            periodoCadastroArquivoFinal.val("");
            divNossoNumero.hide("slow");
            nossoNumero.val("");
            return;
        }

        if (Number(this.value) === 1) {
            divPeriodo.show("slow");
            divNossoNumero.hide("slow");
            nossoNumero.val("");
        } else {
            divNossoNumero.show("slow");
            divPeriodo.hide("slow");
            periodoCadastroArquivoInicial.val("");
            periodoCadastroArquivoFinal.val("");
        }
    });
    $(document).on("reset", "#formRelatorioRetorno", function () {
        $("#formRelatorioRetorno").get(0).reset();
        $("#formRelatorioRetornoPdf").get(0).reset();
        $("#formRelatorioRetornoPdf").get(0).reset();
    });
}(window.jQuery, window, document));