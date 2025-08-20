(function ($, window, document) {
    $(document).on("change", "#UFOrigemID", function () {
        carregarMunicipioPorUF(this.value, $("#MunicipioOrigemID"), null);
    });
    $(document).on("change", "#UFDestinoID", function () {
        carregarMunicipioPorUF(this.value, $("#MunicipioDestinoID"), null);
    });
    $(document).on("change", "#MeioTransporteValorID", function () {
        //Veículo_Próprio = 864,
        //Veículo_Oficial_do_CREA = 865,
        //Aéreo = 866,
        //Ônibus = 867
        $("#divMeioTransporteAereo, #divMeioTransporteTerrestre").hide("slow");
        var divRetorno = $("#divRetorno");

        switch (Number(this.value)) {
            case 864:
                $("#DataPrevisaoVoo").val("");
                $("#HoraPrevisaoVoo").val("");
                $("#AuxilioTraslado").bootstrapSwitch("state", false);
                $("#divMeioTransporteTerrestre").show("slow");
                divRetorno.removeClass("col-md-4");
                divRetorno.addClass("col-md-12");
                break;
            case 866:
                var auxilioTrasladoJaInformado = $("#AuxilioTrasladoJaInformado").val();

                if (verificaValor(auxilioTrasladoJaInformado) && auxilioTrasladoJaInformado.toLowerCase() === "true") {
                    $("#AuxilioTraslado").bootstrapSwitch("state", false);
                    $("#AuxilioTraslado").bootstrapSwitch("disabled", true);
                }
                else
                    $("#AuxilioTraslado").bootstrapSwitch("disabled", false);

                $("#ComDeslocamentoTerrestre").bootstrapSwitch("state", false);
                $("#Distancia").val("");
                $("#spanDistancia").empty();
                $("#divMeioTransporteAereo").show("slow");
                divRetorno.removeClass("col-md-4");
                divRetorno.addClass("col-md-12");
                break;
            default:
                divRetorno.removeClass("col-md-12");
                divRetorno.addClass("col-md-4");
                $("#DataPrevisaoVoo").val("");
                $("#HoraPrevisaoVoo").val("");
                $("#AuxilioTraslado").bootstrapSwitch("state", false);
                $("#ComDeslocamentoTerrestre").bootstrapSwitch("state", false);
                $("#Distancia").val("");
                break;
        }
    });
    $(document).on("switchChange.bootstrapSwitch", "#Retorno", function (event, state) {
        exibirJustificativa(state, $("#MunicipioDestinoID").select2("val"));
    });
    $(document).on("change", "#MunicipioDestinoID", function () {
        exibirJustificativa($("#Retorno").bootstrapSwitch("state"), this.value);
        carregarDistancia($("#ComDeslocamentoTerrestre").bootstrapSwitch("state"), $("#MunicipioOrigemID").select2("val"), this.value);
    });
    $(document).on("change", "#MunicipioOrigemID", function () {
        carregarDistancia($("#ComDeslocamentoTerrestre").bootstrapSwitch("state"), this.value, $("#MunicipioDestinoID").select2("val"));
    });
    $(document).on("switchChange.bootstrapSwitch", "#ComDeslocamentoTerrestre", function (event, state) {
        carregarDistancia(state, $("#MunicipioOrigemID").select2("val"), $("#MunicipioDestinoID").select2("val"));
    });
    $(document).on("switchChange.bootstrapSwitch", "#UtilizarInicioPermanenciaPrevisaoVoo", function (event, state) {
        if (state) {
            $("#DataPrevisaoVoo").val($("#DataInicio").val());
            $("#HoraPrevisaoVoo").val($("#HoraInicio").val());
        } else {
            $("#DataPrevisaoVoo").val("");
            $("#HoraPrevisaoVoo").val("");
        }
    });
}(window.jQuery, window, document));

function abrirModalAdicionarRoteiro() {
    var divAlert = $(".alert-dismissible");
    if (divAlert.length !== 0) divAlert.find("button").click();

    $("#HoraInicio, #HoraFim, #HoraPrevisaoVoo").timepicker({ defaultTime: null });
    $("#AuxilioTraslado, #UtilizarInicioPermanenciaPrevisaoVoo, #ComDeslocamentoTerrestre, #Retorno").bootstrapSwitch();
    $("#modalBodyAdicionarRoteiro").find("select").select2();

    var dataLimite = new Date();
    if (verificaValor($("#PrimeiroMunicipioOrigemID").val())) {
        var dataHoraFimRoteiroAnteriorSplit = $("#DataHoraFimRoteiroAnterior").val().split("/");
        dataLimite = new Date(dataHoraFimRoteiroAnteriorSplit[2].substring(0, 4), dataHoraFimRoteiroAnteriorSplit[1] - 1, dataHoraFimRoteiroAnteriorSplit[0]);
        $("#MeioTransporteValorID").trigger("change");
    }

    configurarCalendarioComLimiteDataInicial($("#DataInicio"), dataLimite);
    configurarCalendarioComLimiteDataInicial($("#DataFim"), dataLimite);
    configurarCalendarioComLimiteDataInicial($("#DataPrevisaoVoo"), dataLimite);

    rebindForm($("#formAdicionarRoteiro"));
    $("#modalAdicionarRoteiro").modal("show");
}
function carregarMunicipioPorUF(uf, dropMunicipio, municipioID) {
    dropMunicipio.prop("disabled", !verificaValor(uf));

    if (!verificaValor(uf)) {
        dropMunicipio.empty();
        dropMunicipio.select2("val", "");
    }
    else {
        $.get(window.contentRoot + "DiariaSolicitacao/ObterMunicipiosPorUF", { uf: uf }).success(function (data) {
            dropMunicipio.empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", municipioID);
        });
    }
}
function fecharModalAdicionarRoteiro() {
    inicializarComponentes();
    $("#modalAdicionarRoteiro").modal("hide");
}
function carregarDistancia(deslocamentoTerrestre, municipioOrigemID, municipioDestinoID) {
    var spanDistancia = $("#spanDistancia");
    spanDistancia.empty();

    if (deslocamentoTerrestre && verificaValor(municipioOrigemID) && verificaValor(municipioDestinoID))
        $.get(window.contentRoot + "DiariaSolicitacao/ObterDistanciaDeslocamentoTerrestre", { municipioOrigemID: municipioOrigemID, municipioDestinoID: municipioDestinoID }).success(function (data) {
            spanDistancia.html(data);
            $("#Distancia").val(data);
        });
}
function exibirJustificativa(retorno, municipioDestinoID) {
    var divJustificativa = $("#divJustificativaRetorno");
    var municipioOrigemID = $("#PrimeiroMunicipioOrigemID").val();

    if (retorno && verificaValor(municipioOrigemID) && verificaValor(municipioDestinoID) && Number(municipioDestinoID) !== Number(municipioOrigemID))
        divJustificativa.show("slow");
    else {
        divJustificativa.hide("slow");
        $("#Justificativa").val("");
    }
}