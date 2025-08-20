function verificarAtualizarAndamento() {
    $("#btnAtualizarAndamento").hide("slow");
    $.unblockUI();
    window.naoBloquear = true;
    var atualizarAndamentoAnuidadeCobrancaHub = $.connection.atualizarAndamentoAnuidadeCobrancaHub;
    $("#progressAtualizarAndamento").css("width", 0 + "%");
    $("#progressAtualizarAndamento").html("0 de 0");
    $("#divMensagem").empty();
    $("#divMensagem").hide("slow");

    atualizarAndamentoAnuidadeCobrancaHub.client.atualizacaoAndamento = function (total, processados) {
        var porcentagem = Math.ceil(Number((Number(processados) / Number(total)) * 100).toFixed(2));
        $("#progressAtualizarAndamento").css("width", porcentagem + "%");
        $("#progressAtualizarAndamento").html(processados + " de " + total);
    };
    atualizarAndamentoAnuidadeCobrancaHub.client.iniciandoAtualizacaoAndamento = function () {
        $("#btnAtualizarAndamento").hide("slow");
    };
    atualizarAndamentoAnuidadeCobrancaHub.client.fimAtualizacaoAndamento = function (mensagem) {
        window.naoBloquear = false;
        $("#divMensagem").html(mensagem);
        $("#divMensagem").show("slow");
        $("#btnAtualizarAndamento").show("slow");
    };

    $.connection.hub.start();
    $.connection.hub.disconnected(function () { setTimeout(function () { $.connection.hub.start(); }, 1000); });
}