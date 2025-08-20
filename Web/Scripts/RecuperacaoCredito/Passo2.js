(function ($, window, document) {
    $.validator.methods.number = function (value, element) {
        return this.optional(element) || !isNaN(Globalize.parseFloat(value));
    };
    $.extend(jQuery.validator.methods, {
        range: function (value, element, param) {
            var val = $.global.parseFloat(value);
            return this.optional(element) || (val >= param[0] && val <= param[1]);
        }
    });
    var fase = {
        Administrativa: 660,
        Executiva: 661
    };
    var tipoCobrancaDividaAtiva =
    {
        CDA: 670,
        CADIN: 672,
        Carta_de_Cobrança: 673,
        Protesto: 674
    };

    $(function () {
        Globalize.culture("pt-BR");
        $("#ValorInicialDevido, #ValorAtualizado, #ValorJurosMora, #ValorDevido").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 18, centsLimit: 2, thousandsSeparator: "", centsSeparator: "," });

        configurarComTermoConfissao();
        $(".datavencimentoparcelatermo").trigger("change");
        $("#TipoProcessoValorID").trigger("change");
    });

    $(document).on("switchChange.bootstrapSwitch", "#ComTermoConfissao", function (event, state) {
        var divTermoConfissao = $("#divTermoConfissao");
        $("#NumeroTermo, #ValorTermoCelebrado, #DataCelebracaoTermo, #QuantidadeTotalParcelasTermo, #QuantidadeTotalParcelasPagasTermo, #ValorParcelaTermo").val("");

        if (state)
            divTermoConfissao.show("slow");
        else
            divTermoConfissao.hide("slow");
    });
    $(document).on("shown.bs.modal", "#modalAdicionarDividaAtiva", function () {
        limparAlertDismissible();

        $("#formModalAdicionarDividaAtiva").get(0).reset();
        reconfigurarSelectTipoCobranca("", tipoCobrancaDividaAtiva);
        $("#RecuperacaoCreditoID", "#formModalAdicionarDividaAtiva").val($("#RecuperacaoCreditoID", "#formPasso2").val());
    });
    $(document).on("change", "#FaseValorID", function () {
        var divCDA = $("#divCDA");
        var divNumeroAcaoExecucaoFiscal = $("#divNumeroAcaoExecucaoFiscal");

        if (!verificaValor(this.value) || Number(this.value) === fase.Administrativa)
            exibirDivCDA();
        else {
            $("#TipoCobrancaValorID").select2("val", "");
            $("#NumeroCDA, #DataEmissaoCDA").val("");
            divCDA.hide("slow");
            divNumeroAcaoExecucaoFiscal.show("slow");
        }

        function exibirDivCDA() {
            $("#NumeroAcaoExecucaoFiscal").val("");
            divNumeroAcaoExecucaoFiscal.hide("slow");
            divCDA.show("slow");
        }
    });
    $(document).on("change", "#TipoCobrancaValorID", function () {
        var numeroCDA = $("#NumeroCDA");
        var dataEmissaoCDA = $("#DataEmissaoCDA");
        var habilitarCamposCDA = Number(this.value) === tipoCobrancaDividaAtiva.CDA || Number(this.value) === tipoCobrancaDividaAtiva.Protesto;

        numeroCDA.prop("readonly", !habilitarCamposCDA);
        dataEmissaoCDA.prop("disabled", !habilitarCamposCDA);

        if (!verificaValor(this.value)) {
            numeroCDA.val("");
            dataEmissaoCDA.val("");
        }
    });
    $(document).on("change", "#ValorAtualizado, #ValorJurosMora", function () {
        var valorAtualizado = $("#ValorAtualizado").val();
        var valorJurosMora = $("#ValorJurosMora").val();
        var valorTotal = Number(verificaValor(valorAtualizado) ? valorAtualizado.replace(",", ".") : 0) + Number(verificaValor(valorJurosMora) ? valorJurosMora.replace(",", ".") : 0);

        $("#spanValorTotalAtualizado").text("R$ " + valorTotal.toFixed(2).replace(".", ","));
    });
    $(document).on("change", "#QuantidadeTotalParcelasTermo, #QuantidadeTotalParcelasPagasTermo, #DataCelebracaoTermo", function () {
        var quantidadeTotalParcelasTermo = $("#QuantidadeTotalParcelasTermo").val();
        var quantidadeTotalParcelasPagasTermo = $("#QuantidadeTotalParcelasPagasTermo").val();
        var dataCelebracaoTermo = $("#DataCelebracaoTermo").val();
        var divParcelasTermoConfissao = $("#divParcelasTermoConfissao");

        var datasVencimentoParcela = new Object();
        divParcelasTermoConfissao.find(".datavencimentoparcelatermo").each(function (index, element) {
            if (verificaValor($(element).val()))
                datasVencimentoParcela[$(element).data("numeroparcela")] = $(element).val();
        });

        divParcelasTermoConfissao.empty();

        if (!verificaValor(quantidadeTotalParcelasTermo) || !verificaValor(quantidadeTotalParcelasPagasTermo) || !verificaValor(dataCelebracaoTermo) || RemoverMascara(dataCelebracaoTermo).length < 8) return;

        divParcelasTermoConfissao.load(contentRoot + "RecuperacaoCredito/CarregarParcelasTermoConfissao", { QuantidadeTotalParcelasTermo: quantidadeTotalParcelasTermo, QuantidadeTotalParcelasPagasTermo: quantidadeTotalParcelasPagasTermo }, function () {
            var dataCelebracaoTermoSplit = dataCelebracaoTermo.split("/");
            dataCelebracaoTermo = new Date(dataCelebracaoTermoSplit[2], dataCelebracaoTermoSplit[1] - 1, dataCelebracaoTermoSplit[0]);

            divParcelasTermoConfissao.find(".datavencimentoparcelatermo").each(function (index, element) {
                $(element).val(datasVencimentoParcela[$(element).data("numeroparcela")]);
                configurarCalendarioComLimiteDataInicial($(element), dataCelebracaoTermo);
            });

            divParcelasTermoConfissao.find(".valoresparcelatermo").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 18, centsLimit: 2, thousandsSeparator: "", centsSeparator: "," });
            rebindForm($("#formPasso2"));
        });
    });
    $(document).on("change", ".datavencimentoparcelatermo", function () {
        var valorParcelaTermo = $("#ValorParcelaTermo").val();
        var numeroParcela = $(this).data("numeroparcela");
        var idTrValorJuros = $("#trValorJurosMora" + numeroParcela);
        var idTrValorINPC = $("#trValorINPC" + numeroParcela);
        var idTrValorDevido = $("#trValorAtualDevido" + numeroParcela);

        if (!verificaValor(RemoverMascara(this.value)) || RemoverMascara(this.value).length < 8 || !verificaValor(valorParcelaTermo)) {
            idTrValorJuros.text("R$ 0,00");
            idTrValorINPC.text("R$ 0,00");
            idTrValorDevido.text("R$ 0,00");
            return;
        }

        obterValoresParcela(numeroParcela, this.value, valorParcelaTermo);
    });
    $(document).on("change", "#ValorParcelaTermo", function () {
        var parcelas = $(".datavencimentoparcelatermo");
        var valorParcelaTermo = this.value;

        if (!verificaValor(valorParcelaTermo)) {
            parcelas.each(function (index, element) {
                var numeroParcela = $(element).data("numeroparcela");
                $("#trValorJurosMora" + numeroParcela).text("R$ 0,00");
                $("#trValorINPC" + numeroParcela).text("R$ 0,00");
                $("#trValorAtualDevido" + numeroParcela).text("R$ 0,00");
            });
            return;
        }

        parcelas.each(function (index, element) {
            if (verificaValor(RemoverMascara($(element).val()))) {
                obterValoresParcela($(element).data("numeroparcela"), $(element).val(), valorParcelaTermo);
            }
        });
    });
    $(document).on("change", "#ProcessoAIPenalidadeID, #ProcessoAISituacaoPenalidadeValorID", function () {
        var processoAIPenalidadeID = $("#ProcessoAIPenalidadeID").select2("val");
        var processoAISituacaoPenalidadeValorID = $("#ProcessoAISituacaoPenalidadeValorID").select2("val");
        var divTermoConfissaoProcessoAI = $("#divTermoConfissaoProcessoAI");
        divTermoConfissaoProcessoAI.empty();

        if (!verificaValor(processoAIPenalidadeID) || !verificaValor(processoAISituacaoPenalidadeValorID)) return;

        divTermoConfissaoProcessoAI.load(contentRoot + "RecuperacaoCredito/CarregarViewTermoConfissao", null, function () {
            configurarComTermoConfissao();
        });
    });
    $(document).on("click", ".btnExcluirDividaAtiva", function () {
        if ($(this).hasClass("disabled")) return;

        var mensagemConfirmacao = $(this).data("mensagemconfirmacao");
        var btnSubmit = $("#" + $(this).data("idbtnsubmit"));

        bootbox.confirm(mensagemConfirmacao, function (result) {
            if (result) btnSubmit.click();
        });
    });
    $(document).on("change", "#TipoProcessoValorID", function () {
        var primeiraAnuidade = $("#PrimeiraAnuidade");
        var segundaAnuidade = $("#SegundaAnuidade");
        var divPrimeiraSegundaAnuidade = $("#divPrimeiraSegundaAnuidade");

        if (!verificaValor(this.value) || Number(this.value) !== 657) {
            primeiraAnuidade.val("");
            segundaAnuidade.val("");
            divPrimeiraSegundaAnuidade.hide("slow");
            return;
        }

        divPrimeiraSegundaAnuidade.show("slow");
    });
}(window.jQuery, window, document));

function reconfigurarSelectTipoCobranca(valorCobranca, tipoCobrancaDividaAtiva) {
    var cobrancas = [
        { id: tipoCobrancaDividaAtiva.CADIN, text: "CADIN" },
        { id: tipoCobrancaDividaAtiva.CDA, text: "CDA" },
        { id: tipoCobrancaDividaAtiva.Carta_de_Cobrança, text: "Carta de Cobrança" },
        { id: tipoCobrancaDividaAtiva.Protesto, text: "Protesto" }
    ];
    $("#TipoCobrancaValorID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: cobrancas }).select2("val", valorCobranca);
}
function adicionarDividaAtivaFechandoModal() {
    $("#modalAdicionarDividaAtiva").modal("hide");
    configurarComTermoConfissao();
    aplicarConfiguracaoCss();
}
function obterValoresParcela(numeroParcela, dataVencimento, valorParcela) {
    var processoAIPenalidadeID = $("#ProcessoAIPenalidadeID").length ? $("#ProcessoAIPenalidadeID").select2("val") : null;
    var processoAISituacaoPenalidadeValorID = $("#ProcessoAISituacaoPenalidadeValorID").length ? $("#ProcessoAISituacaoPenalidadeValorID").select2("val") : null;
    var recuperacaoCreditoID = $("#RecuperacaoCreditoID", "#formPasso2").val();
    var tipoDividaRecuperacaoCreditoValorID = $("#TipoDividaRecuperacaoCreditoValorID").val();
    var form = {
        RecuperacaoCreditoID: recuperacaoCreditoID,
        TipoDividaRecuperacaoCreditoValorID: tipoDividaRecuperacaoCreditoValorID,
        ProcessoAIPenalidadeID: processoAIPenalidadeID,
        ProcessoAISituacaoPenalidadeValorID: processoAISituacaoPenalidadeValorID,
        Numero: numeroParcela,
        DataVencimento: dataVencimento,
        ValorParcela: valorParcela
    };

    $.post(contentRoot + "RecuperacaoCredito/ObterValoresParcela", form).done(function (data) {
        if (data.EhValido) {
            $("#trValorJurosMora" + numeroParcela).text(data.ValorJurosMora);
            $("#trValorINPC" + numeroParcela).text(data.ValorINPC);
            $("#trValorAtualDevido" + numeroParcela).text(data.ValorAtualDevido);
            return;
        }

        Mensagem({ texto: data.Mensagem, dialog: false, okbutton: false, tipo: "erro" });
    });
}
function configurarComTermoConfissao() {
    if ($("#ComTermoConfissao").length <= 0) return;

    $("#ComTermoConfissao").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
    $("#ValorTermoCelebrado, #ValorParcelaTermo").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 18, centsLimit: 2, thousandsSeparator: "", centsSeparator: "," });
    configurarCalendarioComLimiteDataFinal($("#DataCelebracaoTermo"), new Date());
    rebindForm($("#formPasso2"));
}