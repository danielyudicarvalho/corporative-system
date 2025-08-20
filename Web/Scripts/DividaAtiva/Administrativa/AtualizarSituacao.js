function verificarAtualizarSituacaoDividaAtivaAdm() {
    $("#btnAtualizarSituacaoDividaAtivaAdm").hide("slow");
    $.unblockUI();
    window.naoBloquear = true;
    var atualizarSituacaoDividaAtivaAdmHub = $.connection.atualizarSituacaoDividaAtivaAdmHub;
    $("#progressAtualizarSituacaoDividaAtivaAdm").css("width", 0 + "%").html("0 de 0");
    $("#divMensagem").empty().hide("slow");

    atualizarSituacaoDividaAtivaAdmHub.client.atualizacao = function (total, processados) {
        var porcentagem = Math.ceil(Number((Number(processados) / Number(total)) * 100).toFixed(2));
        $("#progressAtualizarSituacaoDividaAtivaAdm").css("width", porcentagem + "%").html(processados + " de " + total);
    };
    atualizarSituacaoDividaAtivaAdmHub.client.iniciandoAtualizacao = function () {
        $("#btnAtualizarSituacaoDividaAtivaAdm").hide("slow");
    };
    atualizarSituacaoDividaAtivaAdmHub.client.fimAtualizacao = function (mensagem) {
        window.naoBloquear = false;
        $("#divMensagem").html(mensagem).show("slow");
        $("#btnAtualizarSituacaoDividaAtivaAdm").show("slow");
    };

    $.connection.hub.start();
    $.connection.hub.disconnected(function () { setTimeout(function () { $.connection.hub.start(); }, 1000); });
}