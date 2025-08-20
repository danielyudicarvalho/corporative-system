var ids = [];

$(document).ready(function () {
    if ($("#todasSolicitacoesCertificado").length) {
        $("#todasSolicitacoesCertificado").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
        $("#todasSolicitacoesCertificado").on("switchChange.bootstrapSwitch", function (event, state) {
            selecionarTodos(state, "cbSolicitacaoAssinaturaCertificado");
        });
    }

    if ($("#todasFichasCertificado").length) {
        $("#todasFichasCertificado").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
        $("#todasFichasCertificado").on("switchChange.bootstrapSwitch", function (event, state) {
            selecionarTodos(state, "cbFichasAssinaturaCertificado");
        });
    }
});

$("#btnAssinarCertificado").on("click", function () {
    $("#btnAssinarCertificado").prop("disabled", true);
    checkboxes = $("input[name='cbSolicitacaoAssinaturaCertificado']:checked");

    if (checkboxes.length === 0) {
        bootbox.alert("Selecione ao menos um Auto de Infração para assinatura!");
        $("#btnAssinarCertificado").prop("disabled", false);
        return;
    }

    ids = [];

    $.each(checkboxes, function () {
        ids.push($(this).val());
    });

    assinarAutoCertificado();

});
$("#btnAssinarFichaCertificado").on("click", function () {
    $("#btnAssinarFichaCertificado").prop("disabled", true);
    checkboxes = $("input[name='cbFichasAssinaturaCertificado']:checked");

    if (checkboxes.length === 0) {
        bootbox.alert("Selecione ao menos uma Ficha de Visita para assinatura!");
        $("#btnAssinarFichaCertificado").prop("disabled", false);
        return;
    }

    ids = [];

    $.each(checkboxes, function () {
        $.each($('li[data-fichaid="' + $(this).val() + '"]'),
            function () {
                ids.push($(this).data("id"));
            });
    });
    assinarFichaCertificado();
});

function selecionarTodos(state, nome) {
    checkboxes = document.getElementsByName(nome);
    for (var i in checkboxes) {
        if (state) {
            $(checkboxes[i]).parent().addClass("active");
        } else {
            $(checkboxes[i]).parent().removeClass("active");
        }
        checkboxes[i].checked = state;
    }
}
function finalizarAssinaturaFiscalizacao() {
    window.location = window.contentRoot + "AssinaturaFiscalizacao/Assinar";
}
function assinarAutoCertificado() {
    if (ids.length === 0)
        finalizarAssinaturaFiscalizacao();
    else {
        var id = ids[0];
        ids.splice(0, 1);

        connectToserver();
        $.get(window.contentRoot + "AssinaturaFiscalizacao/ObterAutoBase64", { id: id }).success(function (data) {
            if (verificaValor(data)) assinarAuto(id, data);
        });
    }
}
function assinarFichaCertificado() {
    if (ids.length === 0)
        finalizarAssinaturaFiscalizacao();
    else {
        var id = ids[0];
        ids.splice(0, 1);

        connectToserver();
        $.get(window.contentRoot + "AssinaturaFiscalizacao/ObterFichaBase64", { id: id }).success(function (data) {
            if (verificaValor(data)) assinarFicha(id, data);
        });
    }
}

var wss;
var $urlWebsocket = "ws://localhost:80/ObterToken";
var $documentoBase64;

//conecta ao websocket
function connectToserver() {
    wss = new WebSocket($urlWebsocket);
    wss.onopen = onOpen;
    //wss.onmessage = onMessageReceived;
    wss.onerror = onError;
    wss.onclose = onClose;
}
//fecha conexão do websocket
function disconnectServer() {
    wss.close();
}
function onOpen(evt) {

    Mensagem({
        texto: "Conexão estabelecida com o Assinador Digital!",
        tipo: "info",
        okbutton: false,
        dialog: false
    });
}
function onClose(evt) {
    disconnectServer();

    //loga no console o codigo de fechamento da conexÃ£o com o websocket
    console.log("Onclose called " + evt);
    console.log("code is " + evt.code);
    console.log("reason is " + evt.reason);
    console.log("wasClean  is " + evt.wasClean);

    //caso ocorrer perda de conexao, exibe code do evento na tela
    //1000 CLOSE_NORMAL
    if (evt.code !== 1000)
        console.log("Conexão encerrada! Código de Erro: " + evt.code);
}
function onError(evt) {
    //em caso de erro no websocket, exibe mensagem erro na tela
    disconnectServer();
    Mensagem({ texto: "Assinador Digital não está aberto!", tipo: "error", okbutton: false, dialog: false });
    $("#btnAssinarCertificado").prop("disabled", false);
    $("#btnAssinarFichaCertificado").prop("disabled", false);
}
//envia mensagem para a aplicaÃ§Ã£o atravÃ©s do websocket
function assinarAuto(id, documentoBase64) {
    if (!verificaValor(documentoBase64)) {
        Mensagem({ texto: "Auto Infração não encontrado", tipo: "error", okbutton: false, dialog: false });
        $("#btnAssinarCertificado").prop("disabled", false);
        return;
    }

    wss.send(JSON.stringify({ Versao: $("#VersaoAssinador").val(), Documento: documentoBase64 }));
    wss.onmessage = function onMessageReceived(evt) {
        var retorno = JSON.parse(evt.data);

        if (retorno.EhValido) {
            $.post(window.contentRoot + "AssinaturaFiscalizacao/AssinarCertificado", { id: id, autoAssinado: retorno.Documento }).success(function (data) {
                if (verificaValor(data)) Mensagem({ texto: data.msg, tipo: data.status, okbutton: false, dialog: false });
            });

        } else
            Mensagem({ texto: retorno.Mensagem, tipo: "error", okbutton: false, dialog: false });

        assinarAutoCertificado();
    };
}
function assinarFicha(id, documentoBase64) {
    if (!verificaValor(documentoBase64)) {
        Mensagem({ texto: "Ficha de Visita não encontrado", tipo: "error", okbutton: false, dialog: false });
        $("#btnAssinarFichaCertificado").prop("disabled", false);
        return;
    }

    wss.send(JSON.stringify({ Versao: $("#VersaoAssinador").val(), Documento: documentoBase64 }));
    wss.onmessage = function onMessageReceived(evt) {
        var retorno = JSON.parse(evt.data);

        if (retorno.EhValido) {
            $.post(window.contentRoot + "AssinaturaFiscalizacao/AssinarFichaCertificado", { id: id, fichaAssinada: retorno.Documento }).success(function (data) {
                if (verificaValor(data)) Mensagem({ texto: data.msg, tipo: data.status, okbutton: false, dialog: false });
            });

        } else
            Mensagem({ texto: retorno.Mensagem, tipo: "error", okbutton: false, dialog: false });

        assinarFichaCertificado();
    };
}