(function ($, window, document) {

    $(function () {
        if ($("#ProfissionalSistemaID").length > 0) {
            $("#ProfissionalSistemaID").select2({
                language: "pt-BR",
                placeholder: "Pesquise informando o CPF, Nome, Número de Registro ou de Visto",
                allowClear: true,
                minimumInputLength: 3,
                ajax: {
                    url: window.contentRoot + "ProfissionalSistema/Select2QueryProfissionaisSistema",
                    dataType: "json",
                    delay: 500,
                    data: function (params) { return { q: params.term, page: params.page }; },
                    processResults: function (data, page) { return { results: data }; },
                    cache: true
                }
            });
        }
    });

    $(document).on("submit", "#formRelatorioExtratoSaldo", function (e) {
        $("#divRelatorio").empty();

        if (verificaValor($("#FormatoImpressao", "#formRelatorioExtratoSaldo").select2("val")) && Number($("#FormatoImpressao", "#formRelatorioExtratoSaldo").select2("val")) === 1) {
            e.preventDefault();

            if ($("#ProfissionalSistemaID", "#formRelatorioExtratoSaldo").length > 0)
                $("#ProfissionalSistemaID", "#formRelatorioExtratoSaldoPdf").val($("#ProfissionalSistemaID", "#formRelatorioExtratoSaldo").select2("val"));

            $("#PeriodoInicial", "#formRelatorioExtratoSaldoPdf").val($("#PeriodoInicial", "#formRelatorioExtratoSaldo").val());
            $("#PeriodoFinal", "#formRelatorioExtratoSaldoPdf").val($("#PeriodoFinal", "#formRelatorioExtratoSaldo").val());
            $("#FormatoImpressao", "#formRelatorioExtratoSaldoPdf").val(1); //1 - PDF;
            $("#formRelatorioExtratoSaldoPdf").submit();
            return;
        }

        setTimeout(function () { $.unblockUI(); }, 3000);
    });
    $(document).on("reset", "#formRelatorioExtratoSaldo", function () {
        $("#formRelatorioExtratoSaldo").get(0).reset();
        $("#formRelatorioExtratoSaldoPdf").get(0).reset();
    });
}(window.jQuery, window, document));