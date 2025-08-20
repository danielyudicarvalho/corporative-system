function verificarAtualizarSituacaoTermoConfissao() {
    $("#btnAtualizarSituacaoTermoConfissao").hide("slow");
    $.unblockUI();
    window.naoBloquear = true;
    var atualizarSituacaoTermoConfissaoHub = $.connection.atualizarSituacaoTermoConfissaoHub;
    $("#progressAtualizarSituacaoTermoConfissao").css("width", 0 + "%").html("0 de 0");
    $("#divMensagem").empty().hide("slow");

    atualizarSituacaoTermoConfissaoHub.client.atualizacao = function (total, processados) {
        var porcentagem = Math.ceil(Number((Number(processados) / Number(total)) * 100).toFixed(2));
        $("#progressAtualizarSituacaoTermoConfissao").css("width", porcentagem + "%").html(processados + " de " + total);
    };
    atualizarSituacaoTermoConfissaoHub.client.iniciandoAtualizacao = function () {
        $("#btnAtualizarSituacaoTermoConfissao").hide("slow");
    };
    atualizarSituacaoTermoConfissaoHub.client.fimAtualizacao = function (mensagem) {
        window.naoBloquear = false;
        $("#divMensagem").html(mensagem).show("slow");
        $("#btnAtualizarSituacaoTermoConfissao").show("slow");
    };

    $.connection.hub.start();
    $.connection.hub.disconnected(function () { setTimeout(function () { $.connection.hub.start(); }, 1000); });
}