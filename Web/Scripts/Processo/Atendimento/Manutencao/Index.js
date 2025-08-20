(function ($, window, document) {
    var eServico = Object.freeze({
        Baixa_de_ART: 1419,
        Registro: 436
    });
    var eSituacaoHistoricoRelatoConsulta = Object.freeze({
        Aguardando_Distribuição: 314,
        Aguardando_Aprovação_Ad_Referendum: 324,
        Aguardando_Aprovação_da_Câmara: 322,
        Relato_Finalizado: 326,
        Aguardando_Aprovação_de_Outras_Câmaras: 340,
        Aguardando_Aprovação_do_Plenário: 338,
        Aguardando_Resposta_Diligência: 320,
        Aguardando_Validação: 1073
    });

    $(function () {
        $("#NumeroProtocoloProcesso").mask("9999/999999-9");
        $("#PessoaIDNoHistorico, #PessoaIDUltimoRelato").select2({
            language: "pt-BR",
            placeholder: "Pesquisar por CPF/Nome",
            allowClear: true,
            minimumInputLength: 3,
            ajax: {
                url: contentRoot + "Processo/Select2QueryParticipantesProcesso",
                dataType: "json",
                delay: 500,
                data: function (params) { return { q: params.term }; },
                processResults: function (data, page) { return { results: data }; },
                cache: true
            }
        });
    });

    $(document).on("change, blur", "#CpfCnpj", function () {
        switch (this.value.replace(/\D/g, "").length) {
            case 11:
                this.value = FormatarCpf(this.value.replace(/\D/g, ""));
                break;
            case 14:
                this.value = FormatarCnpj(this.value.replace(/\D/g, ""));
                break;
        }
    });
    $(document).on("change", "#ServicoID", function () {
        if (verificaValor(this.value)) {
            switch (Number(this.value)) {
                case eServico.Baixa_de_ART:
                    $("#dvRegistro").show("slow");
                    $("#dvSecai").hide("slow");
                    break;
                case eServico.Registro:
                    $("#dvSecai").show("slow");
                    $("#dvRegistro").hide("slow");
                    break;
                default:
                    esconderDivRegistroSecai();
                    break;
            }
        } else
            esconderDivRegistroSecai();

        function esconderDivRegistroSecai() {
            $("#dvRegistro, #dvSecai").hide("slow");
            $("#ComRegistroAtestado").select2("val", "");
            $("#EhSecai").select2("val", "");
        }
    });
    $(document).on("change", "#SituacaoHistoricoRelatoValorIDUltimoRelato", function () {
        var valor = verificaValor(this.value) ? this.value : 0;

        $("#PessoaIDUltimoRelato").empty().select2("val", "");
        $("#AreaDiligenciaID").select2("val", "");
        $("#ProfissionalSistemaConselheiroValidadorID").select2("val", "");
        $("#PessoaIDUltimoRelato, #AreaDiligenciaID").val("");
        $("#divPessoaIDUltimoRelato, #divAreaDiligencia").hide();

        // situacoes que nao podem passar pessoa
        switch (Number(valor)) {
            case eSituacaoHistoricoRelatoConsulta.Aguardando_Distribuição:
            case eSituacaoHistoricoRelatoConsulta.Aguardando_Aprovação_Ad_Referendum:
            case eSituacaoHistoricoRelatoConsulta.Aguardando_Aprovação_da_Câmara:
            case eSituacaoHistoricoRelatoConsulta.Relato_Finalizado:
            case eSituacaoHistoricoRelatoConsulta.Aguardando_Aprovação_de_Outras_Câmaras:
            case eSituacaoHistoricoRelatoConsulta.Aguardando_Aprovação_do_Plenário:
                $("#divPessoaIDUltimoRelato, #divAreaDiligencia").hide("slow");
                break;
            case eSituacaoHistoricoRelatoConsulta.Aguardando_Resposta_Diligência:
                $("#divAreaDiligencia").show("slow");
                break;
            default:
                $("#divPessoaIDUltimoRelato").show("slow");
                break;
        }

        // Para a situação último relato "Aguardando_Validação", exibir a Lista de Conselheiros Validadores
        if (Number(valor) == eSituacaoHistoricoRelatoConsulta.Aguardando_Validação)
            $("#divConselheiroValidador").show("slow");
        else
            $("#divConselheiroValidador").hide("slow");

    });
}(window.jQuery, window, document));