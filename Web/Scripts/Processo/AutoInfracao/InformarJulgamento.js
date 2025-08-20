(function ($, window, document) {
    $(function () {
        $("#GeradoOficioManual").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
        $("#Arquivo").fileinput({
            language: "pt-BR",
            maxFileCount: 1,
            uploadUrl: window.contentRoot + "ProcessoAutoInfracao/UploadAnexoDecisaoJulgamento",
            showUpload: true,
            showRemove: true,
            required: true,
            allowedFileExtensions: ["pdf", "p7s"]
        }).on("filesuccessremove", function () {
            $.get(window.contentRoot + "ProcessoAutoInfracao/RemoverAnexoDecisaoJulgamento");
        });
        $("#NumeroAR").mask("aa 99999999 9 aa");
        configurarSelect2Relator();

        exibirDadosPostagem($("#GeradoOficioManual").is(":checked"));
        $("#ProcessoAIInstanciaJulgadoraID").trigger("change");
    });

    $(document).on("switchChange.bootstrapSwitch", "#GeradoOficioManual", function (event, state) {
        exibirDadosPostagem(state);
    });
    $(document).on("change", "#SituacaoPenalidadeValorID", function () {
        //734 NULIDADE
        //585 Arquivamento

        if (verificaValor(this.value) && (Number(this.value) === 734 || Number(this.value) === 585)) {
            $.get(window.contentRoot + "ProcessoAutoInfracao/Select2MotivosPorSituacaoProcessoAIJulgamentoRelator", { situacao: this.value }).success(function (data) {
                $("#ProcessoMotivoID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
            });
            $("#divProcessoMotivo").show("slow");
        }
        else {
            $("#ProcessoMotivoID").select2("val", "");
            $("#divProcessoMotivo").hide("slow");
        }
    });
    $(document).on("change", "#ProcessoAIInstanciaJulgadoraID", function () {
        var selectRelatorProcesso = $("#RelatorProcessoID");
        selectRelatorProcesso.prop("disabled", false);
        selectRelatorProcesso.rules("add", { required: true });
        configurarSelect2Relator();
        rebindForm("#formInformarJulgamento");

        if (!verificaValor(this.value)) return;

        $.get(window.contentRoot + "ProcessoAutoInfracao/InstanciaJulgadoraEhPlenarioCONFEA", { processoAIInstanciaJulgadoraID: this.value }).success(function (ehPlenarioCONFEA) {
            if (ehPlenarioCONFEA) {
                selectRelatorProcesso.prop("disabled", true);
                selectRelatorProcesso.rules("add", { required: false });
                configurarSelect2Relator();
                selectRelatorProcesso.select2("val", "");
                rebindForm("#formInformarJulgamento");
            }
        });
    });

    function exibirDadosPostagem(exibir) {
        if (exibir) {
            $("#divPostagemAR").show("slow");
        } else {
            $("#divPostagemAR").hide("slow");
            $("#NumeroAR, #DataEnvioAR, #DataRecebimentoAR").val("");
        }
    }
    function configurarSelect2Relator() {
        $("#RelatorProcessoID").select2({
            language: "pt-BR",
            placeholder: "Pesquise informando o CPF, Nome, Número de Registro ou Número de Visto",
            allowClear: true,
            minimumInputLength: 3,
            ajax: {
                url: window.contentRoot + "ProcessoAutoInfracao/Select2QueryProfissionaisSistema",
                dataType: "json",
                delay: 500,
                data: function (params) { return { q: params.term, page: params.page }; },
                processResults: function (data, page) { return { results: data }; },
                cache: true
            }
        });
    }
}(window.jQuery, window, document));