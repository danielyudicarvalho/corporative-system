(function ($, document) {
    $(function () {
        calcularDataPrescricaoValorAtualizadoMulta();
    });

    $(document).on("click", "#btnGerarProcessoDividaAtiva", function () {
        $("#formGerarProcessoDividaAtiva").submit();
    });
    $(document).on("click", "#btnDevolverParaInstrucao", function () {
        bootbox.confirm("Deseja realmente devolver o processo para instrução?", function (result) {
            if (result) $("#devolverParaInstrucaoProcessoAIModal").modal("show");
        });
    });
    $(document).on("change", "#DataTermoInicial", function () {
        calcularDataPrescricaoValorAtualizadoMulta();
    });
    $(document).on("show.bs.modal", "#devolverParaInstrucaoProcessoAIModal", function () {
        $("#ProcessoMotivoID", "#formDevolverParaInstrucao").select2("val", "");
        $("#Justificativa", "#formDevolverParaInstrucao").val("");
        $.get(contentRoot + "DividaAtivaAdministrativa/ObterMotivosDevolvidoPelaDividaAtiva").success(function (data) {
            $("#ProcessoMotivoID", "#formDevolverParaInstrucao").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
        });

        limparAlertDismissible();
    });
}(window.jQuery, document));

function calcularDataPrescricaoValorAtualizadoMulta() {
    var dataTermoInicial = $("#DataTermoInicial").val();
    var dataAutuacao = $("#DataAutuacao").val();
    var valorMulta = $("#ValorOriginal").val();
    $("#ValorAtualizadoMulta, #DataPrescricao, #DataInicioJuros").val("");

    if (verificaValor(dataTermoInicial) && verificaValor(dataAutuacao) && verificaValor(valorMulta)) {
        $.get(contentRoot + "DividaAtivaAdministrativa/CalcularValoresDataPrescricaoDividaAtivaAI", { dataTermoInicial: dataTermoInicial, dataAutuacao: dataAutuacao, valorMulta: valorMulta }).success(function (data) {
            if (data.EhValido) {
                $("#DataPrescricao").text(data.DataPrescricao);
                $("#DataInicioJuros").text(data.DataInicioJuros);
                $("#ValorAtualizadoMulta").text(data.ValorAtualizado);
            } else {
                Mensagem({ texto: data.Mensagem, dialog: false, okbutton: false, tipo: "erro" });
                $("#ValorAtualizadoMulta").text("");
                $("#DataPrescricao, #DataInicioJuros").val("");
            }
        });
    }
}