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

    $(function () {
        Globalize.culture("pt-BR");
        $("#ValorDesconto").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 18, centsLimit: 2, thousandsSeparator: "", centsSeparator: "," });
        aplicarConfiguracaoCss();
    });

    $(document).on("show.bs.modal", "#modalAdicionarDesconto", function () {
        limparAlertDismissible();

        $("#formModalAdicionarDesconto").get(0).reset();
        $.get(window.contentRoot + "DividaAtivaExecutiva/ObterMotivosDescontoGerarMemoriaCalculoPagamento").success(function (data) {
            $("#ProcessoMotivoID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
        });
    });
    $(document).on("click", ".btnVisualizarMemoriaCalculo", function () {
        var data = $(this).data("data");
        var valorOriginal = $(this).data("valororiginal");
        var valorAtualizado = $(this).data("valoratualizado");
        var calculo = $(this).data("calculo");

        $("#dataMemoriaCalculoVisualizar").html(data);
        $("#valorOriginalMemoriaCalculoVisualizar").html(valorOriginal);
        $("#valorAtualizadoMemoriaCalculoVisualizar").html(valorAtualizado);
        $("#calculoMemoriaCalculoVisualizar").html(calculo);
        $("#modalVisualizarMemoriaCalculoFaseExecutiva").modal("show");
    });
    $(document).on("click", "#btnAtualizarValorTotal", function () {
        calcularTotal();
    });
    $(document).on("change", "#PercentualHonorarioSucumbencia", function () {
        calcularValorHonorario(this.value);
    });
}(window.jQuery, window, document));

function adicionarDescontoFechandoModal() {
    $("#modalAdicionarDesconto").modal("hide");
    aplicarConfiguracaoCss();
    calcularTotal();
}
function calcularTotal() {
    var valorTotal = parseFloat($("#MemoriaCalculoValorAtualizadoFinal").val().replace(".", "").replace(",", "."));
    var valorDesconto = 0;

    if ($("#hdValorTotalDesconto").length > 0)
        valorDesconto = parseFloat($("#hdValorTotalDesconto").val().replace(".", "").replace(",", "."));

    var total = valorTotal - valorDesconto;
    $("#spValorTotal").text(total.toLocaleString("pt-br", { style: "currency", currency: "BRL" }));
}
function calcularValorHonorario(percentualHonorarios) {
    $("#spValorHonorario").empty();

    if (!verificaValor(percentualHonorarios)) return;

    var valorAtualizadoAcao = parseFloat($("#MemoriaCalculoValorAtualizadoAcao").val().replace(".", "").replace(",", "."));
    $("#spValorHonorario").text((valorAtualizadoAcao / 100 * percentualHonorarios).toLocaleString("pt-br", { style: "currency", currency: "BRL" }));
}