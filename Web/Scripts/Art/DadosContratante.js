var eTipoContratante = Object.freeze({
    PESSOA_FÍSICA: 207,
    PESSOA_JURÍDICA_DE_DIREITO_PRIVADO: 208,
    PESSOA_JURÍDICA_DE_DIREITO_PÚBLICO: 209,
    PESSOA_FÍSICA_ESTRANGEIRA: 210,
    PESSOA_JURÍDICA_ESTRANGEIRA: 211
});

(function ($, window, document) {

    $(function () {
        $("#EnderecoArt_Cep").mask("99.999-999");

        if ($("#EnderecoArt_PaisID").is("select") && (!verificaValor($("#EnderecoArt_PaisID").val()) || Number($("#EnderecoArt_PaisID").select2("val")) === 0)) {
            $("#EnderecoArt_PaisID").select2("val", 31); //Brasil 31
        }

        if (verificaValor($("#EnderecoArt_Cep").val())) {
            $("#btnLiberarCep").show("slow");
            $("#EnderecoArt_Cep").prop("readonly", true);
            $("#btnPesquisarCep").prop("disabled", true);
            $("#EnderecoArt_PaisID").prop("disabled", true);
        }

        if (!verificaValor($("#TipoContratanteValorID").val())) {
            $("#CpfCnpjContratante").prop("readonly", true);
            $("#NomeContratante").prop("readonly", true);
        }

        if (verificaValor($("#TipoArtValorID").val()) && Number($("#TipoArtValorID").val()) === 197) {
            $("#CpfCnpjContratante").mask("99.999.999/9999-99");
            $("#TipoContratanteValorID").find("option").each(function (index, element) {
                $(element).prop("disabled", Number(element.value) !== 208 && Number(element.value) !== 209 && verificaValor(element.value));
            });
            $("#TipoContratanteValorID").select2();
        }

        if (verificaValor($("#TipoContratanteValorID").select2("val")))
            montarMascaraCpfCnpjContratante($("#TipoContratanteValorID").select2("val"));
    });

    $(document).on("blur", "#CpfCnpjContratante", function () {
        if (verificaValor(RemoverMascara(this.value)))
            buscarDadosContratante(this.value);
    });
    $(document).on("click", "#btnLiberarCep", function () {
        liberarCepContratante();
    });
    $(document).on("change", "#TipoContratanteValorID", function () {
        $("#NomeContratante").val("");
        $("#CpfCnpjContratante").val("");
        montarMascaraCpfCnpjContratante(this.value);
    });
    $(document).on("click", "#btnPesquisarCep", function () {
        var cep = $("#EnderecoArt_Cep").val();
        if (!verificaValor(cep.replace(/\D/g, ""))) {
            bootbox.alert("Informe o CEP!");
            return;
        }

        $("#btnLiberarCep").show("slow");
        $("#EnderecoArt_Cep").prop("readonly", true);
        $("#EnderecoArt_PaisID").prop("disabled", true);
        $("#btnPesquisarCep").prop("disabled", true);

        $("#dvEndereco").load(window.contentRoot + "Art/ObterEnderecoContratante", { 'cep': cep }, function () {
            $("#dvEndereco").find("select").select2();
            rebindForm("#formDadosContratante");
            if (verificaValor($("#TipoContratanteValorID").select2("val")))
                montarMascaraCpfCnpjContratante($("#TipoContratanteValorID").select2("val"));
        });
    });
    $(document).on("change", "#EnderecoArt_UnidadeFederativaID", function () {
        if (verificaValor(this.value))
            carregaMunicipio(this.value, null);
        else
            $("#EnderecoArt_MunicipioID").empty().select2().select2("val", "");
    });
    $(document).on("change", "#EnderecoArt_PaisID", function () {
        if (verificaValor(this.value)) {
            //Brasil 31
            if (Number(this.value) === 31) {
                $("#dvEndereco").empty();
                $("#dvCep").show("slow");
                liberarCepContratante();
            } else {
                $("#dvCep").hide("slow");

                if ($("#Logradouro").length === 0) {
                    $("#dvEndereco").load(window.contentRoot + "Art/ObterEnderecoContratanteInternacional", function () {
                        rebindForm("#formDadosContratante");
                        $("#dvEndereco").find("select").select2();
                        if (verificaValor($("#TipoContratanteValorID").select2("val")))
                            montarMascaraCpfCnpjContratante($("#TipoContratanteValorID").select2("val"));
                    });
                }
            }
        } else
            $("#dvCep").hide("slow");
    });
}(window.jQuery, window, document));

function liberarCepContratante() {
    $("#EnderecoArt_Cep").val("");
    $("#dvEndereco").empty();
    $("#btnLiberarCep").hide("slow");
    $("#EnderecoArt_Cep").prop("readonly", false);
    $("#EnderecoArt_PaisID").prop("disabled", false);
    $("#btnPesquisarCep").prop("disabled", false);
}
function validaInput(validar) {
    $("input.opcional").each(function () {
        $(this).rules("add", { required: validar });
    });
}
function mascaraPF() {
    $("#CpfCnpjContratante").mask("999.999.999-99");
}
function mascaraPJ() {
    $("#CpfCnpjContratante").mask("99.999.999/9999-99");
}
function readonlyContratante(readonly) {
    $("#NomeContratante").prop("readonly", readonly);
    $("#CpfCnpjContratante").prop("readonly", readonly);
}
function carregaMunicipio(unidadeFederativaID, municipioID) {
    $.get(window.contentRoot + "Municipio/ObterPorUnidadeFederativaID", { unidadeFederativaID: unidadeFederativaID }).success(function (data) {
        $("#EnderecoArt_MunicipioID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", municipioID);
    });
}
function buscarDadosContratante(cpfcnpj) {
    $.get(window.contentRoot + "Art/BuscarDadosContratante", { cpfcnpj: cpfcnpj, tipoArt: $("#TipoArtValorID").val() }).success(function (data) {
        var nome = data;
        if (verificaValor(nome)) {
            $("#NomeContratante").val(nome);
            if (!verificaValor($("#EnderecoArt_Cep").val())) {
                $("#dvAgrupadorEndereco").load(window.contentRoot + "Art/BuscarEnderecoContratante", { cpfcnpj: cpfcnpj, tipoArt: $("#TipoArtValorID").val() }, function () {
                    $("#dvAgrupadorEndereco").find("select").select2();
                    if (verificaValor($("#EnderecoArt_Cep").val())) {
                        $("#btnLiberarCep").show("slow");
                        $("#EnderecoArt_Cep").prop("readonly", true);
                        $("#btnPesquisarCep").prop("disabled", true);
                        $("#EnderecoArt_PaisID").prop("disabled", true);
                    }

                    rebindForm("#formDadosContratante");
                    if (verificaValor($("#TipoContratanteValorID").select2("val")))
                        montarMascaraCpfCnpjContratante($("#TipoContratanteValorID").select2("val"));
                });
            }
        } else
            $("#NomeContratante").val("");
    });
}
function montarMascaraCpfCnpjContratante(tipoContratanteValorID) {
    readonlyContratante(false);
    switch (Number(tipoContratanteValorID)) {
        case eTipoContratante.PESSOA_FÍSICA:
            mascaraPF();
            validaInput(true);
            break;
        case eTipoContratante.PESSOA_FÍSICA_ESTRANGEIRA:
            mascaraPF();
            validaInput(false);
            break;
        case eTipoContratante.PESSOA_JURÍDICA_DE_DIREITO_PRIVADO:
        case eTipoContratante.PESSOA_JURÍDICA_DE_DIREITO_PÚBLICO:
            mascaraPJ();
            validaInput(true);
            break;
        case eTipoContratante.PESSOA_JURÍDICA_ESTRANGEIRA:
            mascaraPJ();
            validaInput(false);
            break;
        default:
            readonlyContratante(true);
            $("#NomeContratante").val("");
            $("#CpfCnpjContratante").val("");
    }
}