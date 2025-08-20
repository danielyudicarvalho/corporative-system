$("#EstaEmPagamento, #FoiGeradoTermoConfissao").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
$("#NossoNumero").mask("999999999999999999");

if ($("#Boleto_NossoNumero").length > 0)
    bloquearPesquisaBoleto();

$(document).on("switchChange.bootstrapSwitch", "#FoiGeradoTermoConfissao", function (element, state) {
    if (state)
        $("#dvInfo").show("slow");
    else
        $("#dvInfo").hide("slow");
});
$(document).on("switchChange.bootstrapSwitch", "#EstaEmPagamento", function (element, state) {
    if (state)
        $("#dvPagamento").show("slow");
    else
        $("#dvPagamento").hide("slow");
});
$('#btnPesquisarBoleto').on("click", function () {
    var valor = $('#NossoNumero').val();
    if (verificaValor(valor))
        pesquisarBoleto(valor);
    else
        $('#dvBoleto').empty();
});
$("#btnLiberarBoleto").on("click", function () {
    $("#NossoNumero").val("");
    $("#dvBoleto").empty();
    $('#btnLiberarBoleto').addClass('hide');
    $('#NossoNumero').prop('readonly', false);
    $("#btnPesquisarBoleto").prop("disabled", false);
});

function bloquearPesquisaBoleto() {
    $('#btnLiberarBoleto').removeClass('hide');
    $('#NossoNumero').prop('readonly', true);
    $("#btnPesquisarBoleto").prop("disabled", true);
}

function pesquisarBoleto(nossoNumero) {
    bloquearPesquisaBoleto();
    $.ajax({
        type: 'Get',
        contentType: 'application/json; charset=utf-8',
        data: { "nossoNumero": nossoNumero },
        dataType: 'html',
        url: contentRoot + 'DividaAtivaAdministrativa/ObterBoleto',
        success: function (resultado) {
            $('#dvBoleto').empty();
            $('#dvBoleto').html(resultado);
        }
    });
}