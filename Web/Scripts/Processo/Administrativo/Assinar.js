var wss;
var $urlWebsocket = "ws://localhost:80/ObterToken";
var $documentoBase64;

(function ($, window, document) {
    $(function () {
        configurarCamposAposFiltro();

        if ($("#ExibirFormConsultaDocumentoAssinaturaJaRealizadaPaginacao").length !== 0 && $("#ExibirFormConsultaDocumentoAssinaturaJaRealizadaPaginacao").val() === "false")
            $($(".formConsultaDocumentoAssinaturaJaRealizadaPaginacao").parents()[3]).hide("slow");
    });

    $(document).on("change", "input[name='todasSolicitacoesLogin']", function () {
        selecionarTodosUsuarios($(this).is(":checked"), "cbSolicitacaoAssinaturaLogin");
    });
    $(document).on("change", "input[name='todasSolicitacoesCertificado']", function () {
        selecionarTodosUsuarios($(this).is(":checked"), "cbSolicitacaoAssinaturaCertificado");
    });
    $(document).on("change", "input[name='todasSolicitacoesCertificadoGovBr']", function () {
        selecionarTodosUsuarios($(this).is(":checked"), "cbSolicitacaoAssinaturaCertificadoGovBr");
    });

    $(document).on("click", ".visualizarDocumento", function (e) {
        e.preventDefault();
        $("#tituloDocumento").text($(this).data("documento-titulo"));
        $("#textoDocumento").empty().append($(this).data("documento-texto"));
        $("#modal-visualizar-documento").modal("show");
    });
    $(document).on("shown.bs.tab", "a[data-toggle='tab']", function () {
        if ($(this).attr("aria-controls") === "jaassinados") {
            $($(".formConsultaDocumentoAssinaturaJaRealizadaPaginacao").parents()[3]).show("slow");
            $($(".formConsultaDocumentosPendentesDeAssinatura").parents()[3]).hide("slow");
            $("#dvNavAssinatura").addClass("hide");
        } else {
            $($(".formConsultaDocumentoAssinaturaJaRealizadaPaginacao").parents()[3]).hide("slow");
            $($(".formConsultaDocumentosPendentesDeAssinatura").parents()[3]).show("slow");
            $("#dvNavAssinatura").removeClass("hide");
        }
    });
}(window.jQuery, window, document));

function configurarCamposAposFiltro() {
    $("#resultadoPesquisa").find("select").select2();
    inicializarComponentes();

    if ($("#frmAssinarLogin").length > 0)
        rebindForm("#frmAssinarLogin");

    if ($("#frmAssinarCertificado").length > 0)
        rebindForm("#frmAssinarCertificado");

    if ($("#frmAssinarCertificadoGovBr").length > 0)
        rebindForm("#frmAssinarCertificadoGovBr");

}
function selecionarTodosUsuarios(selecionarTodos, nome) {
    $("." + nome).each(function (index, element) {
        if (selecionarTodos)
            $(element).parent().addClass("active");
        else
            $(element).parent().removeClass("active");

        $(element).prop("checked", selecionarTodos);
    });
}
function finalizarAssinatura() {
    window.location = window.contentRoot + "ProcessoAdministrativo/Assinar";
}
function finalizarAssinaturaCertificado(existe) {
    if (existe === true)
        configurarAssinaturaCertificado();
    else
        finalizarAssinatura();
}
function configurarAssinaturaCertificado() {
    $.ajax({
        url: window.contentRoot + "ProcessoAdministrativo/ConfigurarAssinaturaCertificado",
        data: { cargoID: $("#CargoID").val() },
        type: "GET",
        dataType: "html",
        success: function (data) {
            $("#dvDocumentoCertificado").empty().append(data);
            assinarDocumento();

        },
        error: function (xhr) {
            error(xhr);
            $("#btnSalvarCertificado").prop("disabled", false);
        }
    });

    contadorWebsoket = 0;
}
function assinarCertificado() {
    $("#btnSalvarCertificado").prop("disabled", true);
    connectToserver();
    configurarAssinaturaCertificado();
}

//conecta ao websocket
function connectToserver() {
    wss = new WebSocket($urlWebsocket);
    wss.onopen = onOpen;
    wss.onmessage = onMessageReceived;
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
    $("#btnSalvarCertificado").prop("disabled", false);
}

//recebe mensagem da aplicaÃ§Ã£o do assinador atravÃ©s do websocket
function onMessageReceived(evt) {
    var retorno = JSON.parse(evt.data);

    if (retorno.EhValido) {
        $("#Solicitacoes_0__ArquivoAssinadoBase64").val(retorno.Documento);
        $("#frmAssinarCertificadoDigital").submit();
    } else {
        Mensagem({ texto: retorno.Mensagem, tipo: "error", okbutton: false, dialog: false });
        $("#btnSalvarCertificado").prop("disabled", false);
    }
}

//envia mensagem para a aplicaÃ§Ã£o atravÃ©s do websocket
function assinarDocumento() {

    $(".clArquivo64").each(function () {
        $documentoBase64 = $(this).val();

        if (!$documentoBase64) {
            Mensagem({ texto: "Documento não encontrado", tipo: "error", okbutton: false, dialog: false });
            $("#btnSalvarCertificado").prop("disabled", false);
            return;
        }

        wss.send(JSON.stringify({ Versao: $("#VersaoAssinador").val(), Documento: $documentoBase64 }));
    });
}

function solicitarAutorizacaoGovBr()
{
    window.location = window.contentRoot + "ProcessoAdministrativo/SolicitarAutorizacaoGovBr";
}