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
var ETipoProprietario = Object.freeze({
    PESSOA_FÍSICA: 207,
    PESSOA_JURÍDICA_DE_DIREITO_PRIVADO: 208,
    PESSOA_JURÍDICA_DE_DIREITO_PÚBLICO: 209,
    PESSOA_FÍSICA_ESTRANGEIRA: 210,
    PESSOA_JURÍDICA_ESTRANGEIRA: 211
});

(function ($, window, document) {
    $(function () {
        Globalize.culture("pt-BR");
        $("#CustoObraValorContrato").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 14, centsLimit: 2, thousandsSeparator: ".", centsSeparator: "," });
        $("#NumeroContrato").trigger("change");
        $("#EnderecoArt_Cep").mask("99.999-999");
        $("#AtividadeRealizadaEscritorioProfissional, #EhAposteriori, #EhPericiaJudicial").bootstrapSwitch();
        $("#EnderecoArt_PaisID").select2("val", "31");//Brasil 31

        if (!verificaValor($("#TipoProprietarioID").val())) {
            $("#CpfCnpjProprietario").prop("readonly", true);
            $("#NomeProprietario").prop("readonly", true);
        }

        if (verificaValor($("#TipoProprietarioID").select2("val")))
            montarMascaraProprietario($("#TipoProprietarioID").select2("val"));
    });

    $("#EnderecoArt_PaisID").on("change", function () {
        if (this.disabled) return;

        if (verificaValor(this.value)) {
            //Brasil 31
            if (Number(this.value) === 31) {
                $("#dvCep").show();
                liberarCep();
            } else {
                $("#dvCep").hide("slow");
                $("#dvEndereco").empty();

                if ($("#Logradouro").length === 0) {
                    $("#dvEndereco").load(window.contentRoot + "ArtObraServico/ObterEnderecoObraServicoInternacional", { pais: this.value }, function () {
                        acoesEndereco();
                        rebindForm("#formDadosObraServico");
                        if (verificaValor($("#TipoProprietarioID").select2("val")))
                            montarMascaraProprietario($("#TipoProprietarioID").select2("val"));
                    });
                }
            }
        } else
            $("#dvCep").hide("slow");
    });
    $(document).on("click", "#btnPesquisarCep", function () {
        var cep = $("#EnderecoArt_Cep").val();
        if (!verificaValor(cep.replace(/\D/g, ""))) {
            bootbox.alert("Informe o CEP!");
            return;
        }

        $("#btnLiberarCep").show();
        $("#EnderecoArt_Cep").prop("readonly", true);
        $("#btnPesquisarCep").prop("disabled", true);
        $("#EnderecoArt_PaisID").prop("disabled", true);

        $("#dvEndereco").load(window.contentRoot + "ArtObraServico/ObterEnderecoObraServico", { cep: cep }, function () {
            $("#dvEndereco").find("select").select2();
            $(".decimal").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 4, centsLimit: 2, thousandsSeparator: "", centsSeparator: "," });
            $("#PaisID").val("31");//Brasil 31
            rebindForm("#formDadosObraServico");
            if (verificaValor($("#TipoProprietarioID").select2("val")))
                montarMascaraProprietario($("#TipoProprietarioID").select2("val"));

            $(document).on("change", "#UnidadeFederativaID", function () {
                if (verificaValor(this.value))
                    carregaMunicipio(this.value, null);
                else
                    $("#MunicipioID").empty().select2().select2("val", "");
            });
            $(document).on("click", "#btnLiberarCep", function () {
                liberarCep();
            });
        });
    });
    $(document).on("click", "#btnCopiarEndereco", function () {
        $("#dvEndereco").load(window.contentRoot + "ArtObraServico/CopiarEnderecoContratante", { artID: $("#ArtID").val() }, function () {
            $("#EnderecoArt_PaisID").prop("disabled", true);
            $("#EnderecoArt_PaisID").select2("val", Number($("#PaisID").val()));

            //Brasil 31
            if (Number($("#PaisID").val()) === 31) {
                $("#btnLiberarCep").show();
                $("#EnderecoArt_Cep").prop("readonly", true);
                $("#btnPesquisarCep").prop("disabled", true);
                $("#dvCep").show();
            } else {
                $("#dvCep").hide("slow");
                $("#EnderecoArt_PaisID").prop("disabled", false);
            }

            acoesEndereco();
        });
    });
    $(document).on("click", "#btnCopiarContratante", function () {
        $.get(window.contentRoot + "ArtObraServico/CopiarDadosContratante", { artID: $("#ArtID").val() }).success(function (data) {
            $("#TipoProprietarioID").select2("val", data.tipoProprietarioID);
            $("#NomeProprietario").val(data.nome);
            $("#CpfCnpjProprietario").val(data.cpfCnpj).trigger("change");
        });
    });
    $(document).on("change", "#NumeroContrato", function () {
        var labelValor = $(".labelCustoObraValorContrato");
        var span = '<span style="color: red;" data-toggle="tooltip" data-placement="top" title="" data-original-title="É obrigatório o preenchimento dos campos marcados com *"> *</span>';

        if (verificaValor(this.value))
            labelValor.html("Custo da Obra:" + span);
        else
            labelValor.html("Valor do Contrato:" + span);

        $("[data-toggle='tooltip']").tooltip();
    });
    $(document).on("change", "#TipoAcaoInstitucionalValorID", function () {
        var numeroConvenio = $("#NumeroConvenio");
        var labelNumeroConvenio = $(".labelNumeroConvenio");
        var span = '<span style="color: red;" data-toggle="tooltip" data-placement="top" title="" data-original-title="É obrigatório o preenchimento dos campos marcados com *"> *</span>';

        if (verificaValor(this.value)) {
            labelNumeroConvenio.html("Número do Convênio:" + span);
            $("[data-toggle='tooltip']").tooltip();
            numeroConvenio.prop("readonly", false);
        }
        else {
            labelNumeroConvenio.html("Número do Convênio:");
            numeroConvenio.prop("readonly", true);
            numeroConvenio.val("");
        }
    });
    $(document).on("focusout", "#NumeroConvenio", function () {
        if (!verificaValor(this.value)) return;

        $.get(window.contentRoot + "Art/ExisteConvenio", { tipoAcao: $("#TipoAcaoInstitucionalValorID").val(), numero: this.value }).success(function (data) {
            if (data.text === "OK") return;
            bootbox.alert(data.text);
        });
    });
    $(document).on("switchChange.bootstrapSwitch", "#AtividadeRealizadaEscritorioProfissional", function (event, state) {
        if ($(this).bootstrapSwitch("state")) {
            $.get(window.contentRoot + "ArtObraServico/VerificaEnderecoProfissional", { artID: $("#ArtID").val() }).success(function (data) {
                if (data.EhValido) {
                    if (verificaValor(data.Endereco)) {
                        bootbox.confirm("Se houver endereços já informados, todos eles serão descartados. Deseja realmente continuar?", function (result) {
                            if (result)
                                montaEnderecoEscritorioProfissional({
                                    Cep: data.Endereco.Cep,
                                    Bairro: data.Endereco.Bairro,
                                    Complemento: data.Endereco.Complemento,
                                    Logradouro: data.Endereco.Logradouro,
                                    MunicipioID: data.Endereco.MunicipioEnderecoID,
                                    MunicipioNome: data.Endereco.MunicipioNome,
                                    Numero: data.Endereco.Numero,
                                    PaisID: data.Endereco.PaisID,
                                    TipoEnderecoValorID: data.Endereco.TipoEnderecoValorID,
                                    UnidadeFederativaID: data.Endereco.UnidadeFederativaEnderecoID,
                                });
                            else
                                $("#AtividadeRealizadaEscritorioProfissional").bootstrapSwitch("state", false, true);
                        });
                    }
                }
                else {
                    Mensagem({ texto: data.Mensagem, dialog: true, okbutton: true, tipo: "alerta" });
                    $("#AtividadeRealizadaEscritorioProfissional").bootstrapSwitch("state", false, true);
                }
            });
        }
    });
    $(document).on("change", "#CpfCnpjProprietario", function () {
        if (verificaValor(this.value)) {
            this.value = this.value.replace(/\D/g, "");
            buscarDadosProprietario(this.value);
        }
    });
    $(document).on("click", ".excluirEnderecoObraServico", function () {
        var id = this.id.replace(/\D/g, "");
        if (verificaValor(id)) {
            bootbox.confirm("Deseja realmente excluir este Endereço?", function (result) {
                if (result) {
                    $.post(window.contentRoot + "ArtObraServico/RemoverEndereco", { enderecoArtID: id }).success(function (data) {
                        $("#divEnderecosObraServico").empty().append(data);
                    });
                }
            });
        }
    });
    $(document).on("click", "#salvarEnderecoObraServico", function () {
        var form = {
            Cep: $("#EnderecoArt_Cep").val(),
            Logradouro: $("#Logradouro").val(),
            Numero: $("#Numero").val(),
            PaisID: $("#PaisID").val(),
            Bairro: $("#Bairro").val(),
            UnidadeFederativaID: $("#UnidadeFederativaID").val(),
            MunicipioID: $("#MunicipioID").val(),
            Complemento: $("#Complemento").val(),
            Cidade: $("#Cidade").val(),
            Estado: $("#Estado").val()
        };

        if (verificaValor($("#Coordenada_TipoPosicaoGeograficaLatitudeValorID").select2("val")))
            form["Coordenada.TipoPosicaoGeograficaLatitudeValorID"] = $("#Coordenada_TipoPosicaoGeograficaLatitudeValorID").select2("val");
        if (verificaValor($("#Coordenada_LatitudeGrau").select2("val")))
            form["Coordenada.LatitudeGrau"] = $("#Coordenada_LatitudeGrau").select2("val");
        if (verificaValor($("#Coordenada_LatitudeMinuto").select2("val")))
            form["Coordenada.LatitudeMinuto"] = $("#Coordenada_LatitudeMinuto").select2("val");
        if (verificaValor($("#Coordenada_LatitudeSegundo").val()))
            form["Coordenada.LatitudeSegundo"] = $("#Coordenada_LatitudeSegundo").val();

        if (verificaValor($("#Coordenada_TipoPosicaoGeograficaLongitudeValorID").select2("val")))
            form["Coordenada.TipoPosicaoGeograficaLongitudeValorID"] = $("#Coordenada_TipoPosicaoGeograficaLongitudeValorID").select2("val");
        if (verificaValor($("#Coordenada_LongitudeGrau").select2("val")))
            form["Coordenada.LongitudeGrau"] = $("#Coordenada_LongitudeGrau").select2("val");
        if (verificaValor($("#Coordenada_LongitudeMinuto").select2("val")))
            form["Coordenada.LongitudeMinuto"] = $("#Coordenada_LongitudeMinuto").select2("val");
        if (verificaValor($("#Coordenada_LongitudeSegundo").val()))
            form["Coordenada.LongitudeSegundo"] = $("#Coordenada_LongitudeSegundo").val();

        var msg = validarFormEndereco(form);
        if (verificaValor(msg)) {
            Mensagem({ texto: msg, tipo: "erro", divPai: "dvEndereco", dialog: false, okbutton: false });
            return;
        }

        $.ajax({
            url: window.contentRoot + "ArtObraServico/SalvarEndereco",
            data: form,
            type: "POST",
            dataType: "html",
            success: function (data) {
                liberarCep();
                $("#divEnderecosObraServico").empty().append(data);
                $("#EnderecoArt_PaisID").select2("val", "31");
            },
            error: function (xhr) {
                $("#divAdicionarEnderecoObraServico").prepend(xhr.responseText);
            }
        });
    });
    $(document).on("click", "#cancelarSalvarEnderecoObraServico", function () {
        $("#EnderecoArt_PaisID").prop("disabled", false);
        $("#EnderecoArt_PaisID").select2("val", 31);
    });
    $(document).on("change", "#TipoProprietarioID", function () {
        $("#NomeProprietario").val("");
        $("#CpfCnpjProprietario").val("");
        montarMascaraProprietario(this.value);
    });
    $(document).on("change", "#FinalidadeArtID", function () {
        var divFinalidade = $("#divFinalidadeTexto");

        //Outro 22
        if (!verificaValor(this.value) || Number(this.value) !== 22) {
            $("#Finalidade").val("");
            divFinalidade.hide("slow");
            return;
        }

        divFinalidade.show("slow");
    });
}(window.jQuery, window, document));

function acoesEndereco() {
    $("#dvEndereco").find("select").select2();
    $(".decimal").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 4, centsLimit: 2, thousandsSeparator: "", centsSeparator: "," });
    $("#EnderecoArt_Cep").val($("#Cep").val());
    $("#EnderecoArt_Cep").mask("99.999-999");
    rebindForm("#formDadosObraServico");

    if (verificaValor($("#TipoProprietarioID").select2("val")))
        montarMascaraProprietario($("#TipoProprietarioID").select2("val"));

    $(document).on("change", "#UnidadeFederativaID", function () {
        if (verificaValor(this.value))
            carregaMunicipio(this.value, null);
        else
            $("#MunicipioID").empty().select2().select2("val", "");
    });
    $(document).on("click", "#btnLiberarCep", function () {
        liberarCep();
    });
}
function mascaraPF() {
    $("#CpfCnpjProprietario").mask("999.999.999-99");
}
function mascaraPJ() {
    $("#CpfCnpjProprietario").mask("99.999.999/9999-99");
}
function readonlyProprietario(readonly) {
    $("#NomeProprietario").prop("readonly", readonly);
    $("#CpfCnpjProprietario").prop("readonly", readonly);
}
function validaInput(validar) {
    $("input.opcional").each(function () {
        $(this).rules("add", { required: validar });
    });
}
function montarMascaraProprietario(tipo) {
    readonlyProprietario(false);

    switch (Number(tipo)) {
        case ETipoProprietario.PESSOA_FÍSICA:
            mascaraPF();
            validaInput(true);
            break;
        case ETipoProprietario.PESSOA_FÍSICA_ESTRANGEIRA:
            mascaraPF();
            validaInput(false);
            break;
        case ETipoProprietario.PESSOA_JURÍDICA_DE_DIREITO_PRIVADO:
        case ETipoProprietario.PESSOA_JURÍDICA_DE_DIREITO_PÚBLICO:
            mascaraPJ();
            validaInput(true);
            break;
        case ETipoProprietario.PESSOA_JURÍDICA_ESTRANGEIRA:
            mascaraPJ();
            validaInput(false);
            break;
        default:
            readonlyProprietario(true);
            $("#NomeProprietario").val("");
            $("#CpfCnpjProprietario").val("");
            break;
    }
}
function montaEnderecoEscritorioProfissional(endereco) {
    $.post(window.contentRoot + "ArtObraServico/IncluirEnderecoProfissional", { endereco: endereco }).success(function (data) {
        liberarCep();
        $("#divEnderecosObraServico").empty().append(data);
    });
}
function carregaMunicipio(unidadeFederativaID, municipioID) {
    $.get(window.contentRoot + "Municipio/ObterPorUnidadeFederativaID", { unidadeFederativaID: unidadeFederativaID }).success(function (data) {
        $("#MunicipioID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", municipioID);
    });
}
function buscarDadosProprietario(cpfcnpj) {
    $.get(window.contentRoot + "Art/BuscarDadosContratante", { cpfcnpj: cpfcnpj, tipoArt: 195 }).success(function (data) {
        $("#NomeProprietario").val(data);
    });
}
function validarFormEndereco(endereco) {
    var valido = "";

    if (!verificaValor(endereco.PaisID))
        valido += "<li>Obrigatório informar o País!</li>";
    if (endereco.PaisID === "31") {

        if (!verificaValor(endereco.Cep))
            valido += "<li>Obrigatório informar o Cep!</li>";
        if (!verificaValor(endereco.UnidadeFederativaID) && !verificaValor(endereco.UnidadeFederativaNome))
            valido += "<li>Obrigatório informar a Unidade Federativa!</li>";
        if (!verificaValor(endereco.MunicipioID) && !verificaValor(endereco.MunicipioNome))
            valido += "<li>Obrigatório informar o Município!</li>";
    } else {

        if (!verificaValor(endereco.Cidade))
            valido += "<li>Obrigatório informar a Cidade!</li>";
        if (!verificaValor(endereco.Estado))
            valido += "<li>Obrigatório informar o Estado!</li>";
    }

    if (!verificaValor(endereco.Logradouro))
        valido += "<li>Obrigatório informar o Logradouro!</li>";
    if (!verificaValor(endereco.Numero))
        valido += "<li>Obrigatório informar o Número!</li>";
    if (!verificaValor(endereco.Bairro))
        valido += "<li>Obrigatório informar o Bairro!</li>";

    valido = verificaValor(valido) ? "<ul>" + valido + "</ul>" : "";
    return valido;
}
function liberarCep() {
    $("#EnderecoArt_Cep").val("");
    $("#dvEndereco").empty();
    $("#btnLiberarCep").hide("slow");
    $("#EnderecoArt_Cep").prop("readonly", false);
    $("#btnPesquisarCep").prop("disabled", false);
    $("#EnderecoArt_PaisID").prop("disabled", false);
}