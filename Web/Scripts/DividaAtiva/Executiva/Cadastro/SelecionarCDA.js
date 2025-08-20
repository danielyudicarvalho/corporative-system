$(document).on("change, blur", "#CpfCnpj",
    function () {
        switch (this.value.replace(/\D/g, '').length) {
            case 11:
                this.value = FormatarCpf(this.value.replace(/\D/g, ''));
                break;
            case 14:
                this.value = FormatarCnpj(this.value.replace(/\D/g, ''));
                break;
        }
    });

$('#btnPesquisarCDA').on("click", function () {
    var valor = $('#CpfCnpjInteressado').val();
    if (verificaValor(valor))
        pesquisarCDA(valor);
    else
        $('#dvCDA').empty();
});
$("#btnLiberarCDA").on("click", function () {
    $("#CpfCnpjInteressado").val("");
    $("#dvCDA").empty();
    $('#btnLiberarCDA').addClass('hide');
    $('#CpfCnpjInteressado').prop('readonly', false);
    $("#btnPesquisarCDA").prop("disabled", false);
});

function bloquearPesquisaCDA() {
    $('#btnLiberarCDA').removeClass('hide');
    $('#CpfCnpjInteressado').prop('readonly', true);
    $("#btnPesquisarCDA").prop("disabled", true);
}

function pesquisarCDA(cpfCnpj) {
    bloquearPesquisaCDA();
    $.ajax({
        type: 'Get',
        contentType: 'application/json; charset=utf-8',
        data: { "cpfCnpj": cpfCnpj },
        dataType: 'html',
        url: contentRoot + 'DividaAtivaExecutiva/ObterCDAs',
        success: function (resultado) {
            $('#dvCDA').empty();
            $('#dvCDA').html(resultado);
            $("#btnAvancar").on("click", function () {
                checkboxes = $(".ckb:checked");
                if (checkboxes.length === 0) {
                    bootbox.alert("Selecione ao menos um processo!");
                    return;
                }
                $("#frmDividaAtivaExecutiva").submit();
            });

            $(document).on("change", "input[name='TodosProcessos']", function () {
                if ($("input[name='TodosProcessos']:checked").length > 0) {
                    $("input[class='ckb']").prop("checked", true);
                    $("input[class='ckb']").parent().addClass("active");
                } else {
                    $("input[class='ckb']").prop("checked", false);
                    $("input[class='ckb']").parent().removeClass("active");
                }
            });
        }
    });
}