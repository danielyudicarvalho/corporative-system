$("#InformarNovoEnderco").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });

configurarCaixaPostal();

$("#UsuarioAssinadorID").select2({
    placeholder: "Informe o nome ou CPF",
    allowClear: true,
    minimumInputLength: 3,
    language: "pt-BR",
    ajax: {
        url: contentRoot + "DividaAtivaAdministrativa/Select2QueryUsuarioAssinadorTermo",
        dataType: "json",
        delay: 1500,
        data: function (params) { return { q: params.term, page: params.page }; },
        processResults: function (data) { return { results: data }; },
        cache: true
    }
});





if (verificaValor($('#Endereco_MunicipioEnderecoID').val())) {
    bloquerPesquisaCep();
}

$(document).on("focus","#Endereco_Cep",function () {
        $(this).mask("99999-999");
});


$("#InformarNovoEnderco").on("switchChange.bootstrapSwitch",
    function (event, state) {
        habilitarNovoEndereco(state);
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
            url: contentRoot + 'DividaAtivaAdministrativa/ConsultarEnderecoTermo',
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

                rebindForm("#formNotificacao");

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

function habilitarNovoEndereco(state) {

    if (state) {
        $("#dvCep").removeClass("hide");
        $("#dvEnderecoEcrea").addClass("hide");
       
    } else {
        $("#dvCep").addClass("hide");
        $("#dvEnderecoEcrea").removeClass("hide");
        $("#btnLiberarCep").click();
    }
}




