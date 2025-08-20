(function ($, window, document) {
    $(".btnTooltip").tooltip();
    $("#Cep").mask("99999-999");

    $(document).on("click", "#btnPesquisarCep", function () {
        var cep = $("#Cep").val();
        if (!verificaValor(cep.replace(/\D/g, ""))) {
            bootbox.alert("Informe o CEP!");
            return;
        }

        $("#btnLiberarCep").removeClass("hide");
        $("#Cep").prop("readonly", true);
        $("#btnPesquisarCep").prop("disabled", true);

        $.ajax({
            type: "Get",
            contentType: "application/json; charset=utf-8",
            data: { cep: cep },
            dataType: "html",
            url: contentRoot + "Endereco/Obter",
            success: function (resultado) {
                $("#resultadoEndereco").empty();
                $("#resultadoEndereco").html(resultado);
                $("#AdicionarEndereco").removeClass("hide");
                $("#resultadoEndereco").find("select").select2();
                rebindForm($("#formInserirEnderecoModal"));
            },
            error: function (data) {
                error(data);
            }
        });
    });
    $(document).on("change", "#UnidadeFederativaEnderecoID", function () {
        if (verificaValor(this.value)) {
            $.get(contentRoot + "Municipio/ObterPorUnidadeFederativaID", { unidadeFederativaID: this.value }).success(function (data) {
                $("#MunicipioEnderecoID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", null);
            });
        } else
            $("#MunicipioEnderecoID").empty().select2().select2("val", "");
    });
    $(document).on("click", "#btnLiberarCep", function () {
        liberarCep();
    });
    $(document).on("shown.bs.modal", "#endereco-dialog-modal", function () {
        liberarCep();
    });
    $(document).on("shown.bs.modal", "#telefone-dialog-modal", function () {
        liberarModalTelefone();
    });
    $(document).on("click", "#AdicionarEndereco", function () {
        $("#formInserirEnderecoModal").submit();
    });
    $(document).on("click", "#AdicionarTelefone", function () {
        $("#formInserirTelefoneModal").submit();
    });
}(window.jQuery, window, document));

function liberarCep() {
    $("#Cep").val("");
    $("#resultadoEndereco").empty();
    $("#btnLiberarCep").addClass("hide");
    $("#Cep").prop("readonly", false);
    $("#btnPesquisarCep").prop("disabled", false);
    $("#AdicionarEndereco").addClass("hide");

    limparAlertDismissible();
}
function fecharModalEndereco() {
    liberarCep();
    $("#endereco-dialog-modal").modal("hide");
}
function fecharModalTelefone() {
    liberarModalTelefone();
    $("#telefone-dialog-modal").modal("hide");
}
function liberarModalTelefone() {
    $("#TipoTelefoneValorID").select2("val", "");
    $("#OperadoraValorID").select2("val", "");
    $("#DDD").select2("val", "");
    $("#Numero").val("");
    $("#Contato").val("");

    limparAlertDismissible();

}