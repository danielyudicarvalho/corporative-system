$.validator.methods.number = function (value, element) {
    return this.optional(element) || !isNaN(Globalize.parseFloat(value));
};
$.extend(jQuery.validator.methods, {
    range: function (value, element, param) {
        var val = $.global.parseFloat(value);
        return this.optional(element) || (val >= param[0] && val <= param[1]);
    }
});

(function ($, document) {
    var valorAnteriorNossoNumero = $("#NossoNumero").val();

    $(function () {
        $("#ParcelamentoJaRealizado, #ParcelamentoRealizadoNoSistemaLegado, #FoiGeradoBoletoHonorarioSucumbencia").bootstrapSwitch();
        $("#ParcelamentoJaRealizado").trigger("change");
    });

    $(document).on("change", "#QuantidadeParcelas", function () {
        carregarParcelas(this.value);
    });

    $(document).on("change", "#DataVencimentoPrimeiraParcela", function () {

        var qtd = $("#QuantidadeParcelas").val();
        if (verificaValor(this.value) && verificaValor(qtd))
            carregarParcelas(qtd);
    });

    $(document).on("switchChange.bootstrapSwitch", "#ParcelamentoJaRealizado", function (event, state) {
        if (state)
            $("#divParcelamentoRealizadoNoSistemaLegado").show("slow");
        else {
            $("#ParcelamentoRealizadoNoSistemaLegado").bootstrapSwitch("state", false);
            $("#divParcelamentoRealizadoNoSistemaLegado").hide("slow");
        }

        carregarViewParcelamento(state, false);
    });
    $(document).on("switchChange.bootstrapSwitch", "#ParcelamentoRealizadoNoSistemaLegado", function (event, state) {
        if (!$("#ParcelamentoJaRealizado").bootstrapSwitch("state")) return;

        carregarViewParcelamento(true, state);
    });
    $(document).on("switchChange.bootstrapSwitch", "#FoiGeradoBoletoHonorarioSucumbencia", function (event, state) {
        if (state)
            $("#divBoletoHonorario").show("slow");
        else
            $("#divBoletoHonorario").hide("slow");

        if ($("#BoletoHonorarioSucumbenciaID").length > 0)
            $("#BoletoHonorarioSucumbenciaID").select2("val", "");
    });
    $(document).on("blur", "#NossoNumero", function () {
        if (verificaValor(this.value)) {
            if (valorAnteriorNossoNumero !== this.value) {
                valorAnteriorNossoNumero = this.value;
                $("#divParcelasNossoNumero").empty().load(window.contentRoot + "DividaAtivaTermoConfissao/CarregarParcelasNossoNumero", { nossoNumero: this.value }, function () {
                    rebindForm("#formGerarTermoConfissao");
                });
            }
        } else
            $("#divParcelasNossoNumero").empty();
    });
    $(document).on("blur", ".nossoNumeroParcela", function () {
        var indice = $(this).data("indice");
        var spanDataVencimento = $("#spanParcelasSistemaLegado_" + indice + "_DataVencimentoParcela");
        var spanValor = $("#spanParcelasSistemaLegado_" + indice + "_ValorParcela");
        var spanDataPagamento = $("#spanParcelasSistemaLegado_" + indice + "_DataPagamento");
        var spanValorPago = $("#spanParcelasSistemaLegado_" + indice + "_ValorPago");

        spanDataVencimento.html("");
        spanValor.html("");
        spanDataPagamento.html("");
        spanValorPago.html("");

        if (!verificaValor(this.value)) return;

        $.get(window.contentRoot + "DividaAtivaTermoConfissao/ObterDadosDaParcelaPeloNossoNumero", { nossoNumero: this.value }).success(function (data) {
            if (!data.EhValido) {
                Mensagem({ texto: data.Mensagem, dialog: false, okbutton: false, tipo: "erro" });
                return;
            }

            spanDataVencimento.html(data.Vencimento);
            spanValor.html(data.Valor);
            spanDataPagamento.html(data.DataPagamento);
            spanValorPago.html(data.ValorPago);
        });
    });
}(window.jQuery, document));

function carregarViewParcelamento(parcelamentoJaRealizado, parcelamentoRealizadoNoSistemaLegado) {
    $("#divParcelamento").empty().load(window.contentRoot + "DividaAtivaTermoConfissao/CarregarViewParcelamento", { dividasIDs: obterIdsProcesso(), parcelamentoJaRealizado: parcelamentoJaRealizado, parcelamentoRealizadoNoSistemaLegado: parcelamentoRealizadoNoSistemaLegado }, function () {
        $("#FoiGeradoBoletoHonorarioSucumbencia, #ParcelamentoRealizadoNoSistemaLegado").bootstrapSwitch();

        if (parcelamentoJaRealizado) configurarCalendarioComLimiteDataFinal($("#DataCelebracaoTermoConfissao"), new Date());

        if (parcelamentoRealizadoNoSistemaLegado) $("#ValorTermoConfissao").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 14, centsLimit: 2, thousandsSeparator: ".", centsSeparator: "," });

        $("#divParcelamento").find("select").select2();
        rebindForm("#formGerarTermoConfissao");
    });
}
function carregarParcelas(qtdParcelas) {
    var divParcelas = $("#divParcelas");
    var data = $("#DataVencimentoPrimeiraParcela").val();
    divParcelas.empty();
    if (!verificaValor(qtdParcelas) || !verificaValor(data)) return;

    if (!$("#ParcelamentoRealizadoNoSistemaLegado").bootstrapSwitch("state")) {
        var dividasIDs = obterIdsProcesso();
        if (dividasIDs.length === 0) return;

        divParcelas.load(window.contentRoot + "DividaAtivaTermoConfissao/CalcularParcelamentoConfissaoDivida", { dividasIDs: dividasIDs, quantidade: qtdParcelas, dataVencimento: data }, function () {
            rebindForm("#formGerarTermoConfissao");
        });
        return;
    }

    divParcelas.load(window.contentRoot + "DividaAtivaTermoConfissao/CarregarParcelasSistemaLegado", { quantidade: qtdParcelas }, function () {
        rebindForm("#formGerarTermoConfissao");
    });
}
function obterIdsProcesso() {
    var dividasIDs = [];
    if ($("input[name='IdsProcessos']").length !== 0) {
        $("input[name='IdsProcessos']").each(function (index, element) {
            dividasIDs.push(Number(element.value));
        });
    }

    return dividasIDs;
}