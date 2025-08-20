function fecharModal() {

    $("#pessoa-area-modal").modal('hide');
}


function fecharModalAfastamento() {

    $("#afastamento-modal").modal('hide');
}


function fecharModalAcesso() {

    $("#conceder-acesso-modal").modal('hide');
}

$(document).on("click", "#btnNovaLotacao", function () {
    var id = $(this).data("id");
    if (!verificaValor(id))
        return;

    $("#dvResultado").load(contentRoot + "Colaborador/InserirLotacao",
        { id: id },
        function () {
            retorno();
        });
});

$(document).on("click", "#btnNovoAfastamento", function () {
    var id = $(this).data("id");
    if (!verificaValor(id))
        return;

    $("#dvResultado").load(contentRoot + "Colaborador/CarregarModalfastamento",
        { id: id },
        function () {
            retornoAfastamento();
        });
});


$(document).on("click", "#btnNovoAcesso", function () {
    var id = $(this).data("id");
    if (!verificaValor(id))
        return;

    $("#dvResultado").load(contentRoot + "Colaborador/CarregarModalAcesso",
        { id: id },
        function () {
            retornoAcesso();
        });
});



$(document).on("click", ".editarLotacao", function () {

    var id = $(this).data("id");
    var pessoAreaID = $(this).data("pessoa-area-id");
    if (!verificaValor(id))
        return;

    $("#dvResultado").load(contentRoot + "Colaborador/EditarLotacao",
        { id: id, pessoAreaID: pessoAreaID },
        function () {
            retorno();
        });
});


function retornoAfastamento() {
    $("#dvResultado").find("select").select2();
    configurarCalendario($("#DataInicio"));
    configurarCalendario($("#DataPrevisaoTermino"));

    if ($("#DataFim").length > 0)
        configurarCalendario($("#DataFim"));

    rebindForm($("#frmAfastamento"));
    $("#afastamento-modal").modal('show');
}

function retornoAcesso() {
    $("#dvResultado").find("select").select2();
    configurarCalendario($("#DataInicio"));
    $('#HoraInicio').timepicker({ defaultTime: null });
    $('#HoraFim').timepicker({ defaultTime: null });
    rebindForm($("#frmAcessos"));   

    $("#conceder-acesso-modal").modal('show');
}



function retorno() {
    $("#dvResultado").find("select").select2();
    configurarCalendario($("#DataInicio"));
    configurarCalendario($("#DataPrevisaoTermino"));

    if ($("#DataFinal").length > 0)
        configurarCalendario($("#DataFinal"));

    rebindForm($("#frmPessoaArea"));
    $("#pessoa-area-modal").modal('show');
}

$(document).on("click", ".novoRamal", function () {

    var id = $(this).data("id");
    var pessoAreaID = $(this).data("pessoa-area-id");
    if (!verificaValor(id))
        return;

    $("#PessoaAreaID", "#formModalInserirRamal").val(pessoAreaID);
    $("#ColaboradorID", "#formModalInserirRamal").val(id);
    $("#Ramal", "#formModalInserirRamal").val("");

    $("#ramal-modal").modal('show');

});

function fecharModalRamal() {
    $("#ramal-modal").modal('hide');
}
