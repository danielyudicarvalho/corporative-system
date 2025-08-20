document.addEventListener("DOMContentLoaded", function () {
    $("#NumeroProtocolo").mask("9999/999999-9");
    $(document).on("click", "#btnpesquisarprotocolo", function () {
        var inputprotocolo = $("#NumeroProtocolo");
        var numeroProtocolo = inputprotocolo.val();
        var divinformacao = $("#divinformacaosolicitacao");
        var btnconfirmar = $("#btnconfirmarrecebimento");
        var btn = $(this);
        divinformacao.empty();
        btnconfirmar.attr("disabled", true);

        if (btn.attr("data-acao") == "limpar") {
            btn.attr("data-acao", "pesquisar");
            btn.removeClass("btn-default");
            btn.addClass("btn-primary");
            btn.text(" Pesquisar");
            inputprotocolo.val("");
            inputprotocolo.focus();
        }
        else if (verificaValor(numeroProtocolo)) {
            $.get(contentRoot + "Solicitacao/InformacaoSolicitacao", { numeroProtocolo: numeroProtocolo }).success(function (data) {
                divinformacao.append(data);
                if (divinformacao.find("#SolicitacaoID").length != 0) {
                    btnconfirmar.attr("disabled", false);
                    btn.attr("data-acao", "limpar");
                    btn.removeClass("btn-primary");
                    btn.addClass("btn-default");
                    btn.text(" Limpar");
                }
            });
        }
    });
});