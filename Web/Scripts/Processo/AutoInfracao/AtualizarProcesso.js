function verificarAtualizarProcesso() {
    $("#btnAtualizarProcesso").hide("slow");
    $.unblockUI();
    window.naoBloquear = true;
    var atualizarProcessoAutoInfracaoHub = $.connection.atualizarProcessoAutoInfracaoHub;
    $("#progressAtualizarProcesso").css("width", 0 + "%").html("0 de 0");
    $("#divMensagem").empty().hide("slow");

    atualizarProcessoAutoInfracaoHub.client.atualizacaoProcesso = function (total, processados) {
        var porcentagem = Math.ceil(Number((Number(processados) / Number(total)) * 100).toFixed(2));
        $("#progressAtualizarProcesso").css("width", porcentagem + "%").html(processados + " de " + total);
    };
    atualizarProcessoAutoInfracaoHub.client.iniciandoAtualizacaoProcesso = function () {
        $("#btnAtualizarProcesso").hide("slow");
    };
    atualizarProcessoAutoInfracaoHub.client.fimAtualizacaoProcesso = function (mensagem) {
        window.naoBloquear = false;
        $("#divMensagem").html(mensagem).show("slow");
        $("#btnAtualizarProcesso").show("slow");
    };

    $.connection.hub.start();
    $.connection.hub.disconnected(function () { setTimeout(function () { $.connection.hub.start(); }, 1000); });
}