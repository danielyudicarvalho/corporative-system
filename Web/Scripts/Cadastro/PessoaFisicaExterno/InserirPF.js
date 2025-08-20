(function ($, window, document) {
    $("#Endereco_Cep").mask("99.999-999");
    $("#InformarTelefone").bootstrapSwitch();

    $(document).on("click", "#btnPesquisarCep", function () {
        var cep = $("#Endereco_Cep").val();
        if (!verificaValor(cep.replace(/\D/g, ""))) {
            bootbox.alert("Informe o CEP!");
            return;
        }

        $("#btnLiberarCep").removeClass("hide");
        $("#Endereco_Cep").prop("readonly", true);
        $("#btnPesquisarCep").prop("disabled", true);

        $.ajax({
            type: "Get",
            contentType: "application/json; charset=utf-8",
            data: { cep: cep },
            dataType: "html",
            url: contentRoot + "PessoaFisicaExterno/ObterEnderecoPorCep",
            success: function (resultado) {
                $("#dvEndereco").empty();
                $("#dvEndereco").html(resultado);
                $("#dvEndereco").find("select").select2();
                rebindForm($("#formInserirSimplificada"));
            },
            error: function (data) {
                error(data);
                liberarCep();
            }
        });
    });
    $(document).on("change", "#Endereco_UnidadeFederativaEnderecoID", function () {
        if (verificaValor(this.value)) {
            $.get(contentRoot + "Municipio/ObterPorUnidadeFederativaID", { unidadeFederativaID: this.value }).success(function (data) {
                $("#Endereco_MunicipioEnderecoID").empty().select2({
                    language: "pt-BR",
                    placeholder: "Selecione...",
                    allowClear: true,
                    data: data
                }).select2("val", null);
            });
        } else
            $("#Endereco_MunicipioEnderecoID").empty().select2().select2("val", "");
    });
    $(document).on("click", "#btnLiberarCep", function () {
        liberarCep();
    });
    $(document).on("switchChange.bootstrapSwitch", "#InformarTelefone", function (event, state) {
        var divTelefone = $("#divTelefone");

        if (state) {
            divTelefone.empty().load(contentRoot + "PessoaFisicaExterno/ObterFormularioTelefone", {}, function () {
                divTelefone.find("select").select2();
                rebindForm($("#formInserirSimplificada"));
                divTelefone.show("slow");
            });
        } else {
            divTelefone.empty();
            divTelefone.hide("slow");
        }
    });
}(window.jQuery, window, document));

function liberarCep() {
    $("#Endereco_Cep").val("");
    $("#dvEndereco").empty();
    $("#btnLiberarCep").addClass("hide");
    $("#Endereco_Cep").prop("readonly", false);
    $("#btnPesquisarCep").prop("disabled", false);
}