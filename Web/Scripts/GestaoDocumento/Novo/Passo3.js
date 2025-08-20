(function ($, window, document) {
    $(function () { });

    $(document).on("click", "#btnAdicionarPalavra", function () {
        var geDocPalavraChaveID = $("#GeDocPalavraChaveID").select2("val");

        if (!verificaValor(geDocPalavraChaveID)) {
            Mensagem({ texto: "Obrigatório informar a palavra chave!", dialog: false, okbutton: false, tipo: "erro", divPai: "divDropPalavras" });
            return;
        }

        $("#GeDocPalavraChaveID", "#formAdicionarPalavra").val(geDocPalavraChaveID);
        $("#formAdicionarPalavra").submit();
    });
}(window.jQuery, window, document));

function fecharModalCadastrarPalavraChave() {
    $("#Descricao", "#formCadastrarPalavraChave").val("");
    $("#divDropPalavras").find("select").select2();

    inicializarComponentes();
    $("#modalCadastrarPalavraChave").modal("hide");
}
function onSuccessAdicionarPalavraChave() {
    $("#GeDocPalavraChaveID").select2("val", "");

    inicializarComponentes();
}
function onFailureAdicionarPalavraChave(erro) {
    $("#divDropPalavras").prepend(erro.responseText);
}