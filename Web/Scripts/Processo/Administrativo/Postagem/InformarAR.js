
$("#MaoPropria").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
$('#NumeroAR').mask('aa999999999aa');

configurarCaixaPostal();

if (verificaValor($('#Endereco_MunicipioEnderecoID').val())) {
    bloquerPesquisaCep();
}

$(function () {
    $('#NumeroAR').focusout(function () {
        this.value = this.value.toLocaleUpperCase();
    });
});

$(document).on("focus","#Endereco_Cep",function () {
        $(this).mask("99999-999");
    });

$("#btnPesquisarCep").on("click",function () {

        var str = $('#Endereco_Cep').val();
        if (str === null || str === '') {
            bootbox.alert("Informe o CEP!");
            return;
        }

        bloquerPesquisaCep();

        $.ajax({
            type: 'Get',
            contentType: 'application/json; charset=utf-8',
            data: { "cep": str },
            dataType: 'html',
            url: contentRoot + 'ProcessoAdmPostagem/ObterEndereco',
            success: function (resultado) {
                $('#dvEndereco').empty();
                $('#dvEndereco').html(resultado);


                if (!verificaValor($('#Endereco_MunicipioEnderecoID').val())) {
                    $('#Endereco_UnidadeFederativaEnderecoID').select2();
                }

                $('#Endereco_UnidadeFederativaEnderecoID').on("change",
                    function () {
                        var selectedUF = $(this).val();

                        if (verificaValor(selectedUF)) {
                            $.get(contentRoot + "Municipio/ObterPorUnidadeFederativaID",
                                { unidadeFederativaID: selectedUF }).success(function (data) {
                                    $('#Endereco_MunicipioEnderecoID').empty().select2({
                                        language: "pt-BR",
                                        placeholder: "Selecione...",
                                        allowClear: true,
                                        data: data
                                    }).select2("val", "");
                                });
                        }
                    });

                $('#Endereco_MunicipioEnderecoID').on("change",
                    function () {
                        var selectedUF = $(this).val();
                        if (verificaValor(selectedUF)) {
                            var data = $('#Endereco_MunicipioEnderecoID').select2('data');
                            $('#Endereco_MunicipioNome').val(data[0].text);
                        }
                    });

                configurarCaixaPostal();

                rebindForm("#formNumeroAR");

            },
            error: function (xhr) {
               error(xhr);
            }
        });
    });

$("#btnLiberarCep").on("click",function () {
        $("#Endereco_Cep").val("");
        $("#dvEndereco").empty();
        $('#btnLiberarCep').addClass('hide');
        $('#Endereco_Cep').prop('readonly', false);
        $("#btnPesquisarCep").prop("disabled", false);
    });


function configurarCaixaPostal() {

    if ($('#Endereco_EhCaixaPostal').length) {
        $('#Endereco_EhCaixaPostal').bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
        $("#Endereco_EhCaixaPostal").on("switchChange.bootstrapSwitch",
            function (event, state) {
                habilitarCaixaPostal(state);
            });
    }
}

function habilitarCaixaPostal(state) {

    if (state) {
        $("#dvCaixa").removeClass("hide");
        $(".endereco").addClass("hide");
        $("#Endereco_Complemento").val("");
        $("#Endereco_Numero").val("");
        $("#Endereco_CaixaPostal").removeAttr('readonly');
    } else {
        $("#dvCaixa").addClass("hide");
        $(".endereco").removeClass("hide");
        $("#Endereco_CaixaPostal").val("");
    }
}


function bloquerPesquisaCep() {
    $('#btnLiberarCep').removeClass('hide');
    $('#Endereco_Cep').prop('readonly', true);
    $("#btnPesquisarCep").prop("disabled", true);
}

function getRascunhoEndereco(indice) {

    var endereco = new Object();
    endereco.logradouro = $("#Enderecos_" + indice + "__Logradouro").val();
    endereco.numero = $("#Enderecos_" + indice + "__Numero").val();
    endereco.cep = $("#Enderecos_" + indice + "__Cep").val();
    endereco.bairro = $("#Enderecos_" + indice + "__Bairro").val();
    endereco.complemento = $("#Enderecos_" + indice + "__Complemento").val();
    endereco.municipioEnderecoID = $("#Enderecos_" + indice + "__MunicipioID").val() === "" ? "0" : $("#Enderecos_" + indice + "__MunicipioID").val();
    endereco.caixaPostal = $("#Enderecos_" + indice + "__CaixaPostal").val();
    endereco.municipioNome = $("#Enderecos_" + indice + "__MunicipioNome").val();
    endereco.unidadeFederativaEnderecoID = $("#Enderecos_" + indice + "__UnidadeFederativaID").val();

    return JSON.stringify(endereco);
}

function copiarEndereco(indice) {
    var cep = $("#Enderecos_" + indice + "__Cep").val();
    var logradouro = $("#Enderecos_" + indice + "__Logradouro").val();
    var numero = $("#Enderecos_" + indice + "__Numero").val();
    var caixaPostal = $("#Enderecos_" + indice + "__CaixaPostal").val();
    var mensagem = "";

    if (caixaPostal === null || caixaPostal === '')
        mensagem = "Deseja copiar o endereço (CEP: " +cep +" - Logradouro: " +logradouro +" - Número: " +numero +") ?";
    else
        mensagem = "Deseja copiar o endereço (CEP: " + cep + " - CaixaPostal: " + caixaPostal + ") ?";

    bootbox.dialog({
        message: mensagem,
        title: "Atenção",
        buttons: {
            success: {
                label: "OK",
                className: "btn-primary",
                callback: function () {
                    $.ajax({
                        type: 'Get',
                        contentType: 'application/json; charset=utf-8',
                        data: { "end": getRascunhoEndereco(indice) },
                        dataType: 'html',
                        url: contentRoot + 'ProcessoAdmPostagem/CopiarEndereco',
                        success: function (resultado) {
                            $('#dvEndereco').empty();
                            $('#dvEndereco').html(resultado);
                            $('#Endereco_Cep').val(cep);
                            bloquerPesquisaCep();
                            configurarCaixaPostal();
                            rebindForm("#formNumeroAR");

                        }
                    });
                }
            },
            danger: {
                label: "Cancelar",
                className: "btn btn-default"
            }
        }
    });
}

