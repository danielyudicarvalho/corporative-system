function verificarAtualizarSituacaoRecuperacaoCredito() {
    $("#btnAtualizarSituacaoRecuperacaoCredito").hide("slow");
    $.unblockUI();
    window.naoBloquear = true;
    var atualizarSituacaoRecuperacaoCreditoHub = $.connection.atualizarSituacaoRecuperacaoCreditoHub;
    $("#progressAtualizarSituacaoRecuperacaoCredito").css("width", 0 + "%").html("0 de 0");
    $("#divMensagem").empty().hide("slow");

    atualizarSituacaoRecuperacaoCreditoHub.client.atualizacao = function (total, processados) {
        var porcentagem = Math.ceil(Number((Number(processados) / Number(total)) * 100).toFixed(2));
        $("#progressAtualizarSituacaoRecuperacaoCredito").css("width", porcentagem + "%").html(processados + " de " + total);
    };
    atualizarSituacaoRecuperacaoCreditoHub.client.iniciandoAtualizacao = function () {
        $("#btnAtualizarSituacaoRecuperacaoCredito").hide("slow");
    };
    atualizarSituacaoRecuperacaoCreditoHub.client.fimAtualizacao = function (mensagem) {
        window.naoBloquear = false;
        $("#divMensagem").html(mensagem).show("slow");
        $("#btnInsereAnuidadeRecuperacaoCredito").show("slow");
        $("#btnAtualizarSituacaoRecuperacaoCredito").show("slow");
    };

    $.connection.hub.start();
    $.connection.hub.disconnected(function () { setTimeout(function () { $.connection.hub.start(); }, 1000); });
}

function verificarInsereAnuidadeRecuperacaoCredito() {
    $("#btnInsereAnuidadeRecuperacaoCredito").hide("slow");
    $.unblockUI();
    window.naoBloquear = true;
    var atualizarSituacaoRecuperacaoCreditoHub = $.connection.atualizarSituacaoRecuperacaoCreditoHub;
    $("#progressInsereAnuidadeRecuperacaoCredito").css("width", 0 + "%").html("0 de 0");
    $("#divMensagem").empty().hide("slow");

    atualizarSituacaoRecuperacaoCreditoHub.client.atualizacao = function (total, processados) {
        var porcentagem = Math.ceil(Number((Number(processados) / Number(total)) * 100).toFixed(2));
        $("#progressInsereAnuidadeRecuperacaoCredito").css("width", porcentagem + "%").html(processados + " de " + total);
    };
    atualizarSituacaoRecuperacaoCreditoHub.client.iniciandoAtualizacao = function () {
        $("#btnInsereAnuidadeRecuperacaoCredito").hide("slow");
    };
    atualizarSituacaoRecuperacaoCreditoHub.client.fimAtualizacao = function (mensagem) {
        window.naoBloquear = false;
        $("#divMensagem").html(mensagem).show("slow");
        $("#btnInsereAnuidadeRecuperacaoCredito").show("slow");
        $("#btnAtualizarSituacaoRecuperacaoCredito").show("slow");
    };

    $.connection.hub.start();
    $.connection.hub.disconnected(function () { setTimeout(function () { $.connection.hub.start(); }, 1000); });
}