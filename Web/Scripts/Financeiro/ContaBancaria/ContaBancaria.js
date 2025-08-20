(function ($, window, document) {
    $(".btnTooltip").tooltip();
    $("#BancoID").select2({
        language: "pt-BR",
        placeholder: "Pesquise informando o nome do banco",
        allowClear: true,
        minimumInputLength: 2,
        ajax: {
            url: window.contentRoot + "ContaBancaria/Select2QueryBanco",
            dataType: "json",
            delay: 500,
            data: function (params) { return { q: params.term, page: params.page }; },
            processResults: function (data, page) { return { results: data }; },
            cache: true
        }
    });

    $(document).on("hide.bs.modal", "#modalContaBancaria", function () {
        liberarModalContaBancaria();
    });
    $(document).on("show.bs.modal", "#modalContaBancaria", function () {
        $("#PessoaID", "#formInserirContaBancariaModal").val($("#PessoaID").val());
    });
    $(document).on("hide.bs.modal", "#modalChavePix", function () {
        liberarModalChavePix();
    });
    $(document).on("show.bs.modal", "#modalChavePix", function () {
        $("#PessoaID", "#formAdicionarChavePixModal").val($("#PessoaID").val());
    });
    $(document).on("change", "#TipoValorID", function () {
        if (!verificaValor(this.value)) {
            removerMascaraChave();
            return;
        }

        var mascaraCPF = "999.999.999-99";
        var mascaraCNPJ = "99.999.999/9999-99";
        var mascaraTelefone = "(99) 99999-9999";

        if (Number(this.value) === 959) {
            $("#Chave").mask(mascaraTelefone);
        }
        else if (Number(this.value) === 1) {
            $("#Chave").mask(mascaraCPF);
            $("#Chave").val($("#CpfCnpj").val());
            $("#Chave").prop("readonly", true);
        }
        else if (Number(this.value) === 2) {
            $("#Chave").mask(mascaraCNPJ);
            $("#Chave").val($("#CpfCnpj").val());
            $("#Chave").prop("readonly", true);
        } else removerMascaraChave();

        function removerMascaraChave() {
            $("#Chave").val("");
            $("#Chave").unmask(mascaraTelefone);
            $("#Chave").unmask(mascaraCPF);
            $("#Chave").unmask(mascaraCNPJ);
            $("#Chave").prop("readonly", false);
        }
    });
}(window.jQuery, window, document));

function fecharModalContaBancaria() {
    liberarModalContaBancaria();
    $("#modalContaBancaria").modal("hide");
    aplicarCSSModal();
    $("[data-toggle='tooltip']").tooltip();
    $("[data-toggle='popover']").popover();
    $(".btnTooltip").tooltip();
}
function fecharModalChavePix() {
    liberarModalChavePix();
    $("#modalChavePix").modal("hide");
    aplicarCSSModal();
    $("[data-toggle='tooltip']").tooltip();
    $("[data-toggle='popover']").popover();
    $(".btnTooltip").tooltip();
}
function liberarModalContaBancaria() {
    $("#formInserirContaBancariaModal").get(0).reset();
}
function liberarModalChavePix() {
    $("#formAdicionarChavePixModal").get(0).reset();
}