$(document).ready(function () {
    $("#Cep").mask("99.999-999");
    $("#EhAposteriori").bootstrapSwitch();

    if (verificaValor($("#Cep").val())) {
        $("#btnLiberarCep").removeClass("hide");
        $("#Cep").prop("readonly", true);
        $("#btnPesquisarCep").prop("disabled", true);
    }

    validarCampoPrevisaoTermino();

    $(document).on("click", "#btnLiberarCep", function () {
        $("#Cep").val("");
        $("#dvEndereco").empty();
        $("#btnLiberarCep").addClass("hide");
        $("#Cep").prop("readonly", false);
        $("#btnPesquisarCep").prop("disabled", false);
    });
    $(document).on("click", "#btnPesquisarCep", function () {
        var cep = $("#Cep").val();
        if (!verificaValor(cep.replace(/\D/g, ""))) {
            bootbox.alert("Informe o CEP!");
            return;
        }

        $("#btnLiberarCep").removeClass("hide");
        $("#Cep").prop("readonly", true);
        $("#btnPesquisarCep").prop("disabled", true);

        $("#dvEndereco").load(window.contentRoot + "ArtCargoFuncao/ObterEnderecoVinculoContratual", { 'cep': cep }, function () {
            $("#dvEndereco").find("select").select2();

            $(document).on("change", "#UnidadeFederativaID", function () {
                if (verificaValor(this.value))
                    carregaMunicipio(this.value, null);
                else
                    $("#MunicipioID").empty().select2().select2("val", "");
            });

            rebindForm("#formVinculoContratual");
        });
    });
    $(document).on("change", "#UnidadeFederativaID", function () {
        if (verificaValor(this.value))
            carregaMunicipio(this.value, null);
        else
            $("#MunicipioID").empty().select2().select2("val", "");
    });
    $(document).on("change", "#TipoAdministracaoValorID", function () {
        $("#UnidadeAdministrativaID").empty().select2("val", "");
        $("#UnidadeAdministrativaID").append($("<option/>", { value: "", text: "SELECIONE" }));

        if (verificaValor(this.value)) {
            $.get(window.contentRoot + "ArtCargoFuncao/ObterUnidadesAdministrativasPorTipoAdministracao", { tipoAdministracaoValorID: this.value }).success(function (data) {
                $("#UnidadeAdministrativaID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val","");
            });
            $("#divUnidadeAdministrativaID").show();
        }
        else {
            $("#UnidadeAdministrativaID").select2("val", "");
            $("#divUnidadeAdministrativaID").hide();
        }
    });
    $(document).on("click", "#btnCopiarEnderecoContratante", function () {
        $("#dvEndereco").load(window.contentRoot + "ArtCargoFuncao/CopiarEnderecoContratante", { id: $("#ArtID").val() }, function () {
            $("#btnLiberarCep").removeClass("hide");
            $("#Cep").prop("readonly", true);
            $("#btnPesquisarCep").prop("disabled", true);

            $("#dvEndereco").find("select").select2();
            $("#Cep").val($("#CopiaCep").val());
            rebindForm("#formVinculoContratual");

            $(document).on("click", "#btnLiberarCep", function () {
                $("#Cep").val("");
                $("#dvEndereco").empty();
                $("#btnLiberarCep").addClass("hide");
                $("#Cep").prop("readonly", false);
                $("#btnPesquisarCep").prop("disabled", false);
            });
            $(document).on("change", "#UnidadeFederativaID", function () {
                if (verificaValor(this.value))
                    carregaMunicipio(this.value, null);
                else
                    $("#MunicipioID").empty().select2().select2("val", "");
            });
        });
    });
    $(document).on("change", "#TipoVinculoValorID", function () {
        validarCampoPrevisaoTermino(this);
    });
});

function validarCampoPrevisaoTermino() {
    if (verificaValor($("#TipoVinculoValorID").select2("val")) && Number($("#TipoVinculoValorID").select2("val")) === 192) {
        $(".labelPrevisaoTermino").text("Previsão do Término*:");
        $("#PrevisaoTermino").rules("add", {
            required: true,
            messages: {
                required: "Campo Obrigatório, quando o tipo do vinculo for de PRESTADOR DE SERVIÇOS!"
            }
        });
    }
    else {
        $(".labelPrevisaoTermino").text("Previsão do Término:");
        $("#PrevisaoTermino").rules("remove");
    }
}
function carregaMunicipio(unidadeFederativaID, municipioID) {
    $.get(window.contentRoot + "Municipio/ObterPorUnidadeFederativaID", { unidadeFederativaID: unidadeFederativaID }).success(function (data) {
        $("#MunicipioID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", municipioID);
    });
}