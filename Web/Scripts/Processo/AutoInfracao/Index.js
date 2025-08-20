(function ($, window, document) {
    $(document).on("change", "#NivelInstancia", function () {
        var select = $('#ProcessoInstanciaID');
        select.empty();
        select.select2("val", "");

        if (verificaValor(this.value)) {
            $.get(window.contentRoot + "ProcessoAutoInfracao/ObterTodasInstanciasAtivasPorNivelSelect2", { nivelInstancia: this.value }).success(function (data) {
                select.select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
                select.prop("disabled", false);
            });
        }
        else
            select.prop("disabled", true);
    });
    $(document).on("change", "#SituacaoProcesso", function () {
        var selectDistribuidoParaPessoaID = $("#DistribuidoParaPessoaID");
        var labelDistribuidoPara = $("#LabelDistribuidoParaPessoaID");
        selectDistribuidoParaPessoaID.empty();
        selectDistribuidoParaPessoaID.select2("val", "");
        selectDistribuidoParaPessoaID.prop("disabled", true);
        labelDistribuidoPara.html("Aguardando Relato De:");

        var selectAnalistaRelatorDiligenciaImpedimentoPessoa = $("#AnalistaRelatorDiligenciaImpedimentoPessoaID");
        var labelAnalistaRelatorDiligenciaImpedimentoPessoaID = $("#LabelAnalistaRelatorDiligenciaImpedimentoPessoaID");
        selectAnalistaRelatorDiligenciaImpedimentoPessoa.empty();
        selectAnalistaRelatorDiligenciaImpedimentoPessoa.select2("val", "");
        selectAnalistaRelatorDiligenciaImpedimentoPessoa.prop("disabled", true);

        var selectTipoDiligenciaImpedimentoValorID = $("#TipoDiligenciaImpedimentoValorID");
        var labelTipoDiligenciaImpedimentoValorID = $("#LabelTipoDiligenciaImpedimentoValorID");
        selectTipoDiligenciaImpedimentoValorID.select2("val", "");
        selectTipoDiligenciaImpedimentoValorID.prop("disabled", true);

        var situacaoProcessoAutoInfracao = Object.freeze({ AGUARDANDO_RELATO: 316, AGUARDANDO_INSTRUÇÃO: 985, IMPEDIMENTO_OU_SUSPEIÇÃO: 766, AGUARDANDO_RESPOSTA_DILIGÊNCIA: 320, DILIGÊNCIA_RESPONDIDA: 321 });
        var urlConsulta = "";
        var select;

        switch (Number(this.value)) {
            case situacaoProcessoAutoInfracao.AGUARDANDO_RELATO:
                urlConsulta = window.contentRoot + "ProcessoAutoInfracao/ObterProfissionaisRelatoresQuePossuamProcessosAiAtribuidosParaRelatoSelect2";
                select = selectDistribuidoParaPessoaID;
                break;
            case situacaoProcessoAutoInfracao.AGUARDANDO_INSTRUÇÃO:
                labelDistribuidoPara.html("Aguardando Instrução De:");
                urlConsulta = window.contentRoot + 'ProcessoAutoInfracao/ObterProfissionaisAnalistasQuePossuamProcessosAiAtribuidosParaInstrucaoTecnicaSelect2';
                select = selectDistribuidoParaPessoaID;
                break;
            case situacaoProcessoAutoInfracao.DILIGÊNCIA_RESPONDIDA:
            case situacaoProcessoAutoInfracao.AGUARDANDO_RESPOSTA_DILIGÊNCIA:
                selectDistribuidoParaPessoaID.prop("disabled", true);
                selectAnalistaRelatorDiligenciaImpedimentoPessoa.prop("disabled", false);
                selectTipoDiligenciaImpedimentoValorID.prop("disabled", false);

                labelAnalistaRelatorDiligenciaImpedimentoPessoaID.html("Diligenciado Pelo Analista/Relator:");
                labelTipoDiligenciaImpedimentoValorID.html("Diligenciado Por:");
                urlConsulta = window.contentRoot + 'ProcessoAutoInfracao/ObterAnalistaRelatoresDiligenciaImpedimentoEmProcessoAutoInfracaoSelect2';
                select = selectAnalistaRelatorDiligenciaImpedimentoPessoa;
                break;
            case situacaoProcessoAutoInfracao.IMPEDIMENTO_OU_SUSPEIÇÃO:
                selectDistribuidoParaPessoaID.prop("disabled", true);
                selectAnalistaRelatorDiligenciaImpedimentoPessoa.prop("disabled", false);
                selectTipoDiligenciaImpedimentoValorID.prop("disabled", false);

                labelAnalistaRelatorDiligenciaImpedimentoPessoaID.html("Declarado Imp/Susp Pelo Analista/Relator:");
                labelTipoDiligenciaImpedimentoValorID.html("Declarado Imp/Susp Por:");
                urlConsulta = window.contentRoot + 'ProcessoAutoInfracao/ObterAnalistaRelatoresDiligenciaImpedimentoEmProcessoAutoInfracaoSelect2';
                select = selectAnalistaRelatorDiligenciaImpedimentoPessoa;
                break;
        }

        if (!verificaValor(urlConsulta)) return;

        $.get(urlConsulta, { situacao: this.value }).success(function (data) {
            select.select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
            select.prop("disabled", false);
        });
    });
    $(document).on("change", "#TipoDocumentoProcessoAutoInfracao", function () {
        var select = $("#AssinadorDocumentoID");
        select.empty();
        select.select2("val", "");

        if (verificaValor(this.value)) {
            $.get(window.contentRoot + "ProcessoAutoInfracao/ObterUsuarioAssinadoresPorTipoDocumentoSelect2", { tipoDocumento: this.value }).success(function (data) {
                select.select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
                select.prop("disabled", false);
            });
        }
        else
            select.prop("disabled", true);
    });
    $(document).on("change", "#AssinadorDocumentoID", function () {
        var select = $("#AssinouDocumento");
        select.select2("val", verificaValor(this.value) ? select.select2("val") : "");
        select.prop("disabled", !verificaValor(this.value));
    });

    $(document).on("change", "#SituacaoProcessoAdm", function () {
        var select = $("#ProcessoMotivoID");
        select.empty();
        select.select2("val", "");
        if (verificaValor(this.value)) {
            $.get(window.contentRoot + "ProcessoAutoInfracao/ObterMotivosPorSituacaoProcessoAdmSelect2", { situacaoProcessoAdministrativo: this.value }).success(function (data) {
                select.select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
                select.prop("disabled", false);
            });
        }
        else
            select.prop("disabled", true);
    });


}(window.jQuery, window, document));