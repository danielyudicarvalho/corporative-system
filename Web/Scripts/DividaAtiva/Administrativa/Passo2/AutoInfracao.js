(function ($, document) {
    $.validator.methods.number = function (value, element) {
        return this.optional(element) || !isNaN(Globalize.parseFloat(value));
    };
    $.extend(jQuery.validator.methods, {
        range: function (value, element, param) {
            var val = $.global.parseFloat(value);
            return this.optional(element) || (val >= param[0] && val <= param[1]);
        }
    });

    $(function () {
        Globalize.culture("pt-BR");

        $("#ValorOriginal, #ValorDevido").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 18, centsLimit: 2, thousandsSeparator: "", centsSeparator: "," });
        $("#NumeroAR").mask("aa 99999999 9 aa");
        $("#AREnviado, #PublicadoEmDiarioOficial, #CadastrarCaixaPostal").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
        $("#EnderecoAutuado_Cep").mask("99999-999");
        $("#dvDataTermoInicial").append('<label id="btnAtualizarDataTermoInicial" class="input-group-addon btn"><span class="glyphicon glyphicon-refresh"></span></label>');

        if (verificaValor($("#EnderecoAutuado_Cep").val())) bloquearCep();
    });

    $(document).on("focusout", "#NumeroAR", function () {
        this.value = this.value.toLocaleUpperCase();
    });
    $(document).on("switchChange.bootstrapSwitch", "#AREnviado", function (event, state) {
        if (state) {
            $(".divArEnviado").show("slow");
            $("#PublicadoEmDiarioOficial").bootstrapSwitch("state", false);
        }
        else
            $(".divArEnviado").hide("slow");
    });
    $(document).on("switchChange.bootstrapSwitch", "#PublicadoEmDiarioOficial", function (event, state) {
        if (state) {
            $(".divDataPublicacaoDiarioOficial").show("slow");
            $("#AREnviado").bootstrapSwitch("state", false);
        }
        else
            $(".divDataPublicacaoDiarioOficial").hide("slow");
    });
    $(document).on("click", "#btnLiberarCep", function () {
        liberarConsultaCep();
    });
    $(document).on("click", "#btnPesquisarCep", function () {
        var cep = $("#EnderecoAutuado_Cep").val();
        if (!verificaValor(cep)) {
            bootbox.alert("Informe o CEP!");
            return;
        }

        bloquearCep();
        $("#dvEndereco").load(contentRoot + "DividaAtivaAdministrativa/ObterEnderecoAutuadoPasso2", { cep: cep, caixaPostal: $("#CadastrarCaixaPostal").bootstrapSwitch("state") }, function () {
            rebindForm($("#formInformacaoProcesso"));
            $("#dvEndereco").find("select").select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true });
        });
    });
    $(document).on("change", "#EnderecoAutuado_UnidadeFederativaID", function () {
        var selectedUF = $(this).val();
        if (verificaValor(selectedUF)) {
            $.get(contentRoot + "Municipio/ObterPorUnidadeFederativaID", { unidadeFederativaID: selectedUF }).success(function (data) {
                $("#EnderecoAutuado_MunicipioID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
            });
        }
    });
    $(document).on("click", "#btnSalvarAvancar", function () {
        if (!$("#PublicadoEmDiarioOficial").bootstrapSwitch("state")) {
            $("#DataPublicacaoDiarioOficial").val("");
            $("#TipoPublicacaoDiarioOficialValorID").select2("val", "");
        }

        if (!$("#AREnviado").bootstrapSwitch("state")) {
            $("#NumeroAR").val("");
            $("#DataRecebimentoAR").val("");
        }

        if ($("#btnLiberarCep").hasClass("hide")) {
            bootbox.alert("Obrigatório realizar a consulta do cep!");
            return;
        }

        $("#formInformacaoProcesso").submit();
    });
    $(document).on("click", "#btnAtualizarDataTermoInicial", function () {
        calcularDataTermoInicialPasso2();
    });
    $(document).on("click", "#btnAtualizarValorMulta", function () {
        calcularValorAtualizadoMulta();
    });
    $(document).on("click", "#btnAtualizarDataPrescricao", function () {
        calcularDataPrescricaoPasso2();
    });
    $(document).on("switchChange.bootstrapSwitch", "#CadastrarCaixaPostal", function (event, state) {
        var cep = $("#EnderecoAutuado_Cep").val();
        liberarConsultaCep();
        $("#EnderecoAutuado_Cep").val(cep);
    });
}(window.jQuery, document));

function bloquearCep() {
    $("#btnLiberarCep").removeClass("hide");
    $("#EnderecoAutuado_Cep").prop("readonly", true);
    $("#btnPesquisarCep").prop("disabled", true);
    $("#btnInserirEndereco").addClass("hide");
}
function calcularValorAtualizadoMulta() {
    var dataTermoInicial = $("#DataTermoInicial").val();
    var dataAutuacao = $("#DataAutuacao").val();
    var valorMulta = $("#ValorOriginal").val();

    if (!verificaValor(dataTermoInicial)) {
        bootbox.alert("Informe a <strong>Data do Termo Inicial</strong>!");
        return;
    }

    if (!verificaValor(dataAutuacao)) {
        bootbox.alert("Informe a <strong>A Data da Autuação</strong>!");
        return;
    }

    if (!verificaValor(valorMulta)) {
        bootbox.alert("Informe o <strong>Valor da Multa</strong>!");
        return;
    }

    $.get(contentRoot + "DividaAtivaAdministrativa/CalcularValorAtualizadoMultaAIPasso2", { dataTermoInicial: dataTermoInicial, dataAutuacao: dataAutuacao, valorMulta: valorMulta }).success(function (data) {
        $("#ValorDevido").val(Number(data).toFixed(2).toString().replace(".", ","));
    });
}
function liberarConsultaCep() {
    $("#EnderecoAutuado_Cep").val("");
    $("#dvEndereco").empty();
    $("#btnLiberarCep").addClass("hide");
    $("#EnderecoAutuado_Cep").prop("readonly", false);
    $("#btnPesquisarCep").prop("disabled", false);
    $("#btnInserirEndereco").removeClass("hide");
}
function calcularDataTermoInicialPasso2() {
    var data = verificaValor($("#DataPublicacaoDiarioOficial").val()) ? $("#DataPublicacaoDiarioOficial").val() : $("#DataRecebimentoAR").val();

    if (!verificaValor(data)) {
        bootbox.alert("Informe a <strong>Data do Recebimento do AR</strong> ou a <strong>Data da Publicação</strong>!");
        return;
    }

    $.get(contentRoot + "DividaAtivaAdministrativa/CalcularDataTermoInicialPasso2", { data: data }).success(function (retorno) {
        $("#DataTermoInicial").val(retorno);
        calcularDataPrescricaoPasso2();

        if (verificaValor($("#DataAutuacao").val()) && verificaValor($("#ValorOriginal").val()))
            calcularValorAtualizadoMulta();
    });
}
function calcularDataPrescricaoPasso2() {
    var dataTermoInicial = $("#DataTermoInicial").val();

    if (!verificaValor(dataTermoInicial)) {
        bootbox.alert("Informe a <strong>Data do Termo Inicial</strong>!");
        return;
    }

    $.get(contentRoot + "DividaAtivaAdministrativa/CalcularDataPrescricaoPasso2", { data: dataTermoInicial }).success(function (data) {
        $("#DataPrescricao").val(data);
    });
}

function finalizarAdicionarEnderecoEcrea() {
    $('#endereco-dialog-modal').modal('hide');
    $("#CadastrarCaixaPostal").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
    bloquearCep();
}