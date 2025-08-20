(function ($, window, document) {
    $(function () {
        $("#arquivoRetorno").fileinput({
            language: "pt-BR",
            maxFileCount: 100,
            allowedFileExtensions: ["RET"],
            showUpload: false,
            showRemove: false
        }).on("fileloaded", function (event, file, previewId, index, reader) {
            var formData = formDataArquivosSelecionados();
            if (verificaValor(formData)) {
                $.ajax({
                    url: contentRoot + "Boleto/ResumoArquivoRetorno",
                    data: formData,
                    processData: false,
                    contentType: false,
                    type: "POST",
                    success: function (data) {
                        $("#resumoretorno").empty().append(data);
                    }
                });
                $("#btnSalvarBaixaArquivoRetorno").prop("disabled", false);
            }
        }).on("fileclear", function (event) {
            $("#btnSalvarBaixaArquivoRetorno").prop("disabled", true);
            $("#resumoretorno").empty();
        });
    });

    $(document).on("click", "#btnSalvarBaixaArquivoRetorno", function () {
        var formData = formDataArquivosSelecionados();
        if (verificaValor(formData)) {
            $.ajax({
                url: contentRoot + "Boleto/BaixaComAqruivoRetorno",
                data: formData,
                processData: false,
                contentType: false,
                type: "POST"
            });
            setTimeout(function () {
                verificarBaixaBoleto();
            }, 500);
        }
    });
}(window.jQuery, window, document));

function verificarBaixaBoleto() {
    esconderDivArquivos();
    exibirDivProcessarBaixaBoleto();

    $.unblockUI();
    window.naoBloquear = true;
    var baixaAutomaticaHub = $.connection.baixaAutomaticaHub;

    baixaAutomaticaHub.client.inicioProcessamentoArquivos = function () {
        $(".progress-bar").css("width", "100%");
        $(".progress-bar").html("Processando arquivos. or favor aguarde...");
    };
    baixaAutomaticaHub.client.fimProcessamentoArquivos = function () {
        $(".progress-bar").css("width", "0");
        $(".progress-bar").html("0%");
    };
    baixaAutomaticaHub.client.atualizacaoProcessamentoBaixaArquivo = function (total, qtdProcessados, qtdBaixada, erros) {
        $("#spanProcessados").text(Number(qtdProcessados).formatMoney(0, ",", ".") + " de " + Number(total).formatMoney(0, ",", "."));
        $("#spanBaixados").text(Number(qtdBaixada).formatMoney(0, ",", "."));

        var porcentagem = Math.ceil(Number((Number(qtdProcessados) / Number(total)) * 100).toFixed(2));
        $(".progress-bar").css("width", porcentagem + "%");
        $(".progress-bar").html(porcentagem + "%");

        if (verificaValor(erros))
            escreverErros(erros);

        if (porcentagem >= 100)
            $(".btninformarnovoarquivo").removeClass("hide");
    };
    $.connection.hub.start().done(function () {
        baixaAutomaticaHub.server.inicioProcessamentoArquivos();
    });
    $.connection.hub.disconnected(function () {
        setTimeout(function () { $.connection.hub.start(); }, 1000);
    });
}
function exibirDivArquivos() {
    $("#divArquivos").show("slow");
    $("#arquivoRetorno").fileinput("clear");
    $("#resumoretorno").empty();
    $("#btnSalvarBaixaArquivoRetorno").prop("disabled", true);
    $("#divProcessarBaixaBoleto").hide("slow");
}
function esconderDivArquivos() {
    $("#divArquivos").hide("slow");
    $("#arquivoRetorno").fileinput("clear");
    $("#resumoretorno").empty();
    $("#btnSalvarBaixaArquivoRetorno").prop("disabled", true);
}
function exibirDivProcessarBaixaBoleto() {
    $("#divProcessarBaixaBoleto").show("slow");
    $("#processamentodalista").show("slow");
    $("#spanProcessados").text("0");
    $("#spanBaixados").text("0");
    $("#errosprocessamento").empty();
}
function escreverErros(erros) {
    var divErros = $("#errosprocessamento");
    divErros.prepend("<span class=\"label label-danger\">" + erros + "</span><br>");
    divErros.scrollTop = 0;
}
function formDataArquivosSelecionados() {
    var qtd = $("#arquivoRetorno").prop("files").length;
    if (qtd > 0) {
        var formData = new FormData();

        Array.from($("#arquivoRetorno").prop("files")).forEach(_file => { formData.append("file", _file); });
        return formData;
    }

    return null;
}