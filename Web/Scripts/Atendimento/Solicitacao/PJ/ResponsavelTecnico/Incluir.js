(function ($, window, document) {
    //Empresa_Especial_no_Sistema_CREA__CONFEA 157
    //Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial 449
    //Renovação_de_Registro_Empresa_Especial 456
    var url = Number($("#TipoEmpresaValorID").val()) === 157 || (Number($("#ServicoID").val()) === 449 || Number($("#ServicoID").val()) === 456) ?
        window.contentRoot + "SolicitacaoPJ/Select2QueryProfissionalSistemaEmpresaEspecial" : window.contentRoot + "SolicitacaoPJ/Select2QueryProfissionalSistema";

    $(function () {
        $("#ProfissionalSistemaID").select2({
            language: "pt-BR",
            placeholder: "Pesquise o Profissional por Nome/CPF/Nº Reg./Nº Visto",
            allowClear: true,
            minimumInputLength: 3,
            ajax: {
                url: url,
                dataType: "json",
                delay: 500,
                data: function (params) {
                    return { q: params.term, page: params.page };
                },
                processResults: function (data) {
                    return { results: data };
                },
                cache: true
            }
        });
        $("#ProlaboreRemuneracao").maskMoney(window.configMaskMoney);
        $("#ConstaComoResponsavelNaCertidao").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });

        if (verificaValor($("#ProfissionalSistemaID").val())) {
            pesquisarArt($("#NumeroArt").val());
            montaListaTitulosECarregarEnderecos($("#ProfissionalSistemaID").val(), true);
        }

        if ($("#VincularSolicitacaoExcepcionalidade").length > 0) {
            $("#VincularSolicitacaoExcepcionalidade").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
            if ($("#VincularSolicitacaoExcepcionalidade").bootstrapSwitch("state"))
                pesquisarSolicitacoesExcepcionalidade();
        }
    });

    $(document).on("change", "#ProfissionalSistemaID", function () {
        $("#TituloProfissionalID").select2("val", "");
        if (verificaValor(this.value))
            montaListaTitulosECarregarEnderecos(this.value, false);
        else {
            var div = $(".divenderecoprofissional");
            div.empty();
            div.hide();
            $("#TituloProfissionalID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: [] });
        }
    });
    $(document).on("change", "#TituloProfissionalID , #FormaContratacaoValorID, #FormaContratacaoEmpresaEspecialValorID, #CargaHorariaTrabalhoDiaria, #VinculoEmpregaticioValorID", function () {
        //Tarefa nº 42897
        //if (this.id === "FormaContratacaoValorID") {
        //Sócio 235 
        //Registro Pessoa Jurídica 390
        //if (Number(this.value) === 235 && Number($("#ServicoID").val()) === 390)) {
        //$("#btnSalvarAvancarResponsavel").hide("slow");
        //$("#btnSalvarResponsavel").show("slow");
        //} else {
        //$("#btnSalvarAvancarResponsavel").show("slow");
        //$("#btnSalvarResponsavel").hide("slow");
        //}
        //}
        //else

        if (this.id === "VinculoEmpregaticioValorID") {
            //Sócio 235
            if (Number(this.value) === 235) {
                if ($("#FormaContratacaoValorID").length > 0) {
                    $("#FormaContratacaoValorID").select2("val", "");
                    $("#FormaContratacaoValorID").parents(".form-group:first").hide("slow");
                } else {
                    $("#FormaContratacaoEmpresaEspecialValorID").select2("val", "");
                    $("#FormaContratacaoEmpresaEspecialValorID").parents(".form-group:first").hide("slow");
                }

            } else {
                if ($("#FormaContratacaoValorID").length > 0)
                    $("#FormaContratacaoValorID").parents(".form-group:first").show("slow");
                else
                    $("#FormaContratacaoEmpresaEspecialValorID").parents(".form-group:first").show("slow");
            }
        }

        //TFS 3115
        //calcularRemuneracao();
    });
    $(document).on("click", "#btnPesquisarArt", function () {
        pesquisarArt();
    });
    $(document).on("click", "#btnSalvarResponsavel, #btnSalvarAvancarResponsavel", function () {
        $("#NumeroArt").val($("input[name='NumeroArtPesquisa']:checked").val());
        if ($("#VincularSolicitacaoExcepcionalidade").length > 0)
            $("#SolicitacaoExcepcionalidadeID").val($("input[name='SolicitacaoExcepcionalidadeIDPesquisa']:checked").val());

        $("#formIncluirResponsavel").submit();
    });
    $(document).on("switchChange.bootstrapSwitch", "#VincularSolicitacaoExcepcionalidade", function (event, state) {
        $("#resultadoPesquisaSolicitacaoExcepcionalidade").empty();

        if (state)
            pesquisarSolicitacoesExcepcionalidade();
    });
    $(document).on("click", "#btnLimparPesquisaArt", function () {
        $("#resultadoPesquisa").empty();
        $("#Numero").val('');
    });

}(window.jQuery, window, document));

function montaListaTitulosECarregarEnderecos(profissionalID, edicao) {
    //Empresa_Especial_no_Sistema_CREA__CONFEA 157
    //Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial 449
    //Renovação_de_Registro_Empresa_Especial 456
    if (verificaValor(profissionalID)) {
        var url = Number($("#TipoEmpresaValorID").val()) === 157 || (Number($("#ServicoID").val()) === 449 || Number($("#ServicoID").val()) === 456) ?
            window.contentRoot + "SolicitacaoPJ/TitulosProfissionalEmpresaEspecial" : window.contentRoot + "SolicitacaoPJ/TitulosProfissional";

        $.get(url, { profissionalID: profissionalID, tituloProfissionalID: $("#TituloProfissionalID").val() }).success(function (data) {
            $("#TituloProfissionalID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data });
            if (!edicao) {
                $("#TituloProfissionalID").select2("val", $("#TituloProfissionalID").val());
                if (data.length === 1)
                    $("#TituloProfissionalID").select2("val", data[0].id);
            }
        });
        $(".divenderecoprofissional").load(window.contentRoot + "SolicitacaoPJ/ObterEnderecoProfissional", { id: profissionalID }, function () { $(".divenderecoprofissional").show("slow"); });
    }
    else {
        $(".divenderecoprofissional").empty().hide("slow");
        $("#TituloProfissionalID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: [] });
    }
}
function pesquisarArt(numeroArt) {
    var numero = verificaValor(numeroArt) ? numeroArt : $("#Numero").val();
    $("#resultadoPesquisa").load(window.contentRoot + "SolicitacaoPJ/PesquisaArtCargoFuncao", { ProfissionalID: $("#ProfissionalSistemaID").val(), Numero: numero }, function () {
    });
}
function pesquisarSolicitacoesExcepcionalidade() {
    $("#resultadoPesquisaSolicitacaoExcepcionalidade").load(window.contentRoot + "SolicitacaoPJ/ObterSolicitacaoesExcepcionalidade",
        {
            profissionalID: $("#ProfissionalSistemaID").val(),
            empresaID: $("#EmpresaSolicitanteID").val(),
            selecionada: $("#SolicitacaoExcepcionalidadeID").val()
        }, function () {
            if ($("input[name='SolicitacaoExcepcionalidadeIDPesquisa']").length === 0)
                $("#VincularSolicitacaoExcepcionalidade").bootstrapSwitch("state", false, true);
        });
}
function calcularRemuneracao() {
    var tituloProfissional = $("#TituloProfissionalID").val();
    var formaContratacao = $("#FormaContratacaoValorID").length > 0 ? $("#FormaContratacaoValorID").select2("val") : $("#FormaContratacaoEmpresaEspecialValorID").select2("val");
    var qtdHorasDiarias = $("#CargaHorariaTrabalhoDiaria").val();
    var remuneracao = $("#ProlaboreRemuneracao");
    var vinculoEmpregaticio = $("#VinculoEmpregaticioValorID").select2("val");

    //Sócio 235
    if (Number(vinculoEmpregaticio) !== 235
        && verificaValor(tituloProfissional)
        && verificaValor(formaContratacao)
        && verificaValor(qtdHorasDiarias)) {
        $.get(window.contentRoot + "SolicitacaoPJ/CalcularRemuneracao",
            {
                tituloProfissional: tituloProfissional,
                formaContratacao: formaContratacao,
                qtdHorasDiarias: qtdHorasDiarias
            }).success(function (data) {
                if (data.EhValido)
                    remuneracao.val(Number(data.Remuneracao).toFixed(2)).focus();
                else
                    Mensagem({ texto: data.Mensagem, tipo: "erro", okbutton: false, dialog: false });
            });
    }
    else
        remuneracao.val(0);
}