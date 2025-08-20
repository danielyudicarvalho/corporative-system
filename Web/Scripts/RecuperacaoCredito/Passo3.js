(function ($, window, document) {
    $(function () {
        $(".accordionfiltro").find(".collapse").collapse("hide");
        carregarParcelamento($("#QuantidadeParcelas").select2("val"), $("#DataVencimentoPrimeiraParcela").val());
    });

    $(document).on("change", "#QuantidadeParcelas", function () {
        carregarParcelamento(this.value, $("#DataVencimentoPrimeiraParcela").val());
    });
    $(document).on("change", "#DataVencimentoPrimeiraParcela", function () {
        carregarParcelamento($("#QuantidadeParcelas").select2("val"), this.value);
    });
}(window.jQuery, window, document));

function carregarParcelamento(quantidadeParcela, dataVencimentoPrimeiraParcela) {
    var divParcelamento = $("#divParcelamento");
    divParcelamento.empty();

    if (!verificaValor(quantidadeParcela) || !verificaValor(RemoverMascara(dataVencimentoPrimeiraParcela)) || RemoverMascara(dataVencimentoPrimeiraParcela).length < 8) return;

    if (verificaValor(quantidadeParcela))
        divParcelamento.load(contentRoot + "RecuperacaoCredito/CarregarParcelamento", { RecuperacaoCreditoID: $("#RecuperacaoCreditoID").val(), QuantidadeParcelas: quantidadeParcela, DataVencimentoPrimeiraParcela: dataVencimentoPrimeiraParcela }, function () { });
}