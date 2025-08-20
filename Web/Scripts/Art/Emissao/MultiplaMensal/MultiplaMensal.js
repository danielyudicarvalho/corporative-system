$.validator.methods.number = function (value, element) {
    return this.optional(element) || !isNaN(Globalize.parseFloat(value));
};
$.extend(jQuery.validator.methods, {
    range: function (value, element, param) {
        //Use the Globalization plugin to parse the value
        var val = $.global.parseFloat(value);
        return this.optional(element) || (val >= param[0] && val <= param[1]);
    }
});
var eTipoContratante = Object.freeze({
    PESSOA_FÍSICA: 207,
    PESSOA_JURÍDICA_DE_DIREITO_PRIVADO: 208,
    PESSOA_JURÍDICA_DE_DIREITO_PÚBLICO: 209,
    PESSOA_FÍSICA_ESTRANGEIRA: 210,
    PESSOA_JURÍDICA_ESTRANGEIRA: 211
});

(function ($, window, document) {

    $(function () {
        Globalize.culture("pt-BR");
    });

    $(document).on("blur", "#CpfCnpjContratante", function () {
        if (verificaValor(this.value)) buscarDadosContratante(this.value);
    });
    $(document).on("click", "#btnLiberarCep", function () {
        liberarConsultaCep();
    });
    $(document).on("change", "#TipoAcaoInstitucionalValorID", function () {
        var numeroConvenio = $("#NumeroConvenio");
        var labelNumeroConvenio = $(".labelNumeroConvenio");

        if (verificaValor(this.value)) {
            labelNumeroConvenio.text("Número do Convênio*:");
            numeroConvenio.prop("readonly", false);
        } else {
            labelNumeroConvenio.text("Número do Convênio:");
            numeroConvenio.prop("readonly", true);
            numeroConvenio.val("");
        }
    });
    $(document).on("focusout", "#NumeroConvenio", function () {
        var numeroConvenio = this.value;
        if (!verificaValor(numeroConvenio)) return;

        $.get(window.contentRoot + "Art/ExisteConvenio", { tipoAcao: $("#TipoAcaoInstitucionalValorID").val(), numero: numeroConvenio }).success(function (data) {
            if (data.text === "OK") return;
            bootbox.alert(data.text);
        });
    });
    $(document).on("change", "#TipoContratanteValorID", function () {
        $("#NomeContratante").val("");
        $("#CpfCnpjContratante").val("");
        montarMascaraCpfCnpjContratante(this.value);
    });
    $(document).on("click", "#btnCopiarEndereco", function () {
        $("#PaisID").select2("val", 31);//Brasil
        $("#dvCep").show("slow");
        $("#btnLiberarCep").removeClass("hide");
        $("#Cep").prop("readonly", true);
        $("#btnPesquisarCep").prop("disabled", true);
        $("#PaisID").prop("disabled", true);

        $("#dvEndereco").load(window.contentRoot + "ArtMultiplaMensal/CopiarEndereco", { pessoaID: $("#EmpresaContratadaID").val() }, function () {
            $("#Cep").val($("#Endereco_Cep").val());
            $("#dvEndereco").find("select").select2();
            $(".decimal").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 4, centsLimit: 2, thousandsSeparator: ".", centsSeparator: "," });
            $("#Cep").mask("99999-999");
            rebindForm("#frmContratanteModal");
        });
    });
    $(document).on("click", "#btnPesquisarCep", function () {
        var cep = $("#Cep").val();
        if (!verificaValor(cep)) {
            bootbox.alert("Informe o CEP!");
            return;
        }

        $("#btnLiberarCep").show("slow");
        $("#Cep").prop("readonly", true);
        $("#btnPesquisarCep").prop("disabled", true);
        $("#PaisID").prop("disabled", true);

        $("#dvEndereco").load(window.contentRoot + "ArtMultiplaMensal/ObterEnderecoNacional", { cep: cep }, function () {
            $("#dvEndereco").find("select").select2();
            $(".decimal").priceFormat({ allowNegative: true, prefix: "", suffix: "", limit: 4, centsLimit: 2, thousandsSeparator: ".", centsSeparator: "," });
            rebindForm("#frmContratanteModal");
        });
    });
    $(document).on("change", "#PaisID", function () {
        if (verificaValor(this.value)) {
            //Brasil 31
            if (Number(this.value) === 31) {
                $("#dvEndereco").empty();
                $("#dvCep").show("slow");
                liberarConsultaCep();
            } else {
                $("#dvCep").hide("slow");

                if ($("#Endereco_Logradouro").length === 0) {
                    $("#dvEndereco").load(window.contentRoot + "ArtMultiplaMensal/EnderecoInternacional", { paisID: this.value }, function () {
                        $("#dvEndereco").find("select").select2();
                        rebindForm("#frmContratanteModal");
                    });
                }
            }
        } else
            $("#dvCep").hide("slow");
    });
    $(document).on("change", "#Endereco_UnidadeFederativaID", function () {
        if (verificaValor(this.value)) {
            $.get(window.contentRoot + "Municipio/ObterPorUnidadeFederativaID", { unidadeFederativaID: this.value }).success(function (data) {
                $("#Endereco_MunicipioID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
            });
        }
    });
    $("#btnNovoContratante").on("click", function () {
        $("#dvResultado").load(window.contentRoot + "ArtMultiplaMensal/NovoContratante", { artId: $("#ArtID").val() }, function () {
            carregar();
            $("#contratante-modal").modal("show");
        });
    });
}(window.jQuery, window, document));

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
    $.get(window.contentRoot + "ArtMultiplaMensal/ExisteContratante", { cpfCnpj: cpfcnpj }, function (data) {
        if (data) {
            $("#PaisID").select2("val", 31);//Brasil 31
            $("#dvCep").show("slow");
            $("#btnLiberarCep").show("slow");
            $("#Cep").prop("readonly", true);
            $("#btnPesquisarCep").prop("disabled", true);
            $("#PaisID").prop("disabled", true);

            $("#dvEndereco").load(window.contentRoot + "ArtMultiplaMensal/PesquisarEnderecoContratante", { cpfCnpj: cpfcnpj }, function (response, xhr) {
                $("#Cep").val($("#Endereco_Cep").val());
                $("#NomeContratante").val($("#Auxiliar").val());
                $("#dvEndereco").find("select").select2();
                $(".decimal").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 4, centsLimit: 2, thousandsSeparator: ".", centsSeparator: "," });
                rebindForm("#frmContratanteModal");
            });
        } else {
            $.get(window.contentRoot + "ArtMultiplaMensal/PesquisarPessoa", { cpfCnpj: cpfcnpj }, function (nome) {
                if (verificaValor(nome))
                    $("#NomeContratante").val(nome);
            });
        }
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
function limpar() {
    $("#contratante-modal").modal("hide");
}
function editar(artID, contratanteArtID) {
    $("#dvResultado").load(window.contentRoot + "ArtMultiplaMensal/EditarContratante", { artID: artID, contratanteArtID: contratanteArtID }, function () {
        carregar();
        $("#contratante-modal").modal("show");
        finalizarRequisicaoAjax();

        if (verificaValor($("#Cep").val())) {
            $("#btnLiberarCep").show("slow");
            $("#Cep").prop("readonly", true);
            $("#btnPesquisarCep").prop("disabled", true);
            $("#PaisID").prop("disabled", true);
        }
    });
}
function carregar() {
    $("select").select2();
    $("#ValorContrato").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 18, centsLimit: 2, thousandsSeparator: ".", centsSeparator: "," });
    $(".decimal").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 4, centsLimit: 2, thousandsSeparator: "", centsSeparator: "," });
    $("#Cep").mask("99999-999");
    configurarCalendario($("#DataInicio"));
    configurarCalendario($("#PrevisaoTermino"));
    rebindForm("#frmContratanteModal");
    aplicarCSSModal();
    montarMascaraCpfCnpjContratante($("#TipoContratanteValorID").select2("val"));
}
function liberarConsultaCep() {
    $("#Cep").val("");
    $("#dvEndereco").empty();
    $("#btnLiberarCep").hide("slow");
    $("#Cep").prop("readonly", false);
    $("#btnPesquisarCep").prop("disabled", false);
    $("#PaisID").prop("disabled", false);
}