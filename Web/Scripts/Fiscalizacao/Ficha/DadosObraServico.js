$.validator.methods.number = function (value, element) {
    return this.optional(element) || !isNaN(Globalize.parseFloat(value));
};
$.extend(jQuery.validator.methods, {
    range: function (value, element, param) {
        var val = $.global.parseFloat(value);
        return this.optional(element) || (val >= param[0] && val <= param[1]);
    }
});
let mapaPropriedadeRural;
let marcadoresMapaPropriedadeRural = [];
let zoomMarcadorMapaPropriedadeRural = 16;


let mapaEndereco;
let marcadoresMapaEndereco = [];
let zoomMarcadorMapaEndereco = 16;


let ETipoLocalObraServico = Object.freeze({
    Lavoura: 9,
    Cartório: 11,
    Revendas_de_Defensivos_Agricolas: 46,
    Receituário_Agronômico: 49,
    Decisão_de_Câmara_Especializada___________Plenário: 56
});
let ETipoDescricaoItemCedulaRural = Object.freeze({
    CONSTRUÇÃO_DE: 454,
    INSTALAÇÃO_DE: 457,
    OUTROS: 453,
    OUTROS_INSUMOS: 456,
    OUTROS_SERVIÇOS: 455,
    REFORMA_DE: 458
});

(function ($, window, document) {
    $(function () {
        CKEDITOR.config.removePlugins("exportpdf");
        CKEDITOR.config.readOnly = false;
        $("#Observacao").ckeditor();
        Globalize.culture("pt-BR");

        if (Number($("#TipoLocalMotivoFiscalizacaoID").select2("val")) === ETipoLocalObraServico.Cartório) {
            $("#CartorioValorCedulaRural").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 18, centsLimit: 2, thousandsSeparator: ".", centsSeparator: "," });
        }

        $("#LatitudePropriedadeRural, #LongitudePropriedadeRural").mask("-99.99?99999");
    });

    $(document).on("change", "#EhPropriedadeRural", function () {
        if (this.value === "true")
            $(".divDadosPropriedadeRural").show("slow");
        else {
            $("#NomePropriedadeRural, #EnderecoPropriedadeRural, #InscricaoEstadualPropriedadeRural").val("");
            $("#PropriedadeRuralMunicipioID").select2("val", "");
            limparMapaPropriedadeRural();
            $(".divDadosPropriedadeRural").hide("slow");
        }
    });
    $(document).on("change", "#TipoLocalMotivoFiscalizacaoID", function () {
        $("#divCartorio, #divDecisaoCamaraEspecializadaPlenario, #divAnoSafra").hide("slow");
        $("#divCartorio").empty();

        switch (Number(this.value)) {
            case ETipoLocalObraServico.Cartório:
                $("#divCartorio").empty().load(window.contentRoot + "FichaVisita/MontarViewCartorio", { id: $("#FichaVisitaID").val() }, function () {
                    $("#divCartorio").find("select").select2();
                    $("#CartorioValorCedulaRural").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 18, centsLimit: 2, thousandsSeparator: ".", centsSeparator: "," });

                    configurarCalendario($("#CartorioDataEmissao"));
                    configurarCalendario($("#CartorioDataValidade"));
                    $("#divCartorio").show("slow");
                });

                $("#divAnoSafra").show("slow");
                break;
            case ETipoLocalObraServico.Decisão_de_Câmara_Especializada___________Plenário:
                $("#divDecisaoCamaraEspecializadaPlenario").show("slow");
                break;
            case ETipoLocalObraServico.Lavoura:
            case ETipoLocalObraServico.Receituário_Agronômico:
            case ETipoLocalObraServico.Revendas_de_Defensivos_Agricolas:
                $("#divAnoSafra").show("slow");
                break;
        }

        bindFormDadosObraServico();
    });
    $(document).on("click", "#btnLiberarCep", function () {
        liberarCepDadosObraServico();
    });
    $(document).on("change", "#TiposServicoFinalidadeID", function () {
        $("#Area, #Descricao").val("");

        if (verificaValor(this.value)) {
            $("#divAreaItemCedulaRural").hide("slow");
            $("#divTipoDescricaoValorID").hide("slow");

        } else
            $("#divTipoDescricaoValorID").show("slow");

    });
    $(document).on("change", "#TipoDescricaoValorID", function () {
        if (verificaValor(this.value)) {
            $("#divTipoFinalidadeCedulaRural").hide("slow");
            $("#divCultura").hide("slow");

            if ($("#TiposFinalidadeCedulaRuralID").length === 1)
                $("#TiposFinalidadeCedulaRuralID").select2("val", "");
        }

        switch (Number(this.value)) {
            case ETipoDescricaoItemCedulaRural.OUTROS:
                $("#divAreaItemCedulaRural").hide("slow");
                $("#divDescricaoItemCedulaRural").show("slow");
                $("#labelDescricao").text("Outros:*");
                break;
            case ETipoDescricaoItemCedulaRural.CONSTRUÇÃO_DE:
                $("#divAreaItemCedulaRural").show("slow");
                $("#divDescricaoItemCedulaRural").show("slow");
                $("#labelDescricao").text("Contrução De:*");
                break;
            case ETipoDescricaoItemCedulaRural.OUTROS_SERVIÇOS:
                $("#divAreaItemCedulaRural").hide("slow");
                $("#divDescricaoItemCedulaRural").show("slow");
                $("#labelDescricao").text("");
                break;
            case ETipoDescricaoItemCedulaRural.OUTROS_INSUMOS:
                $("#divAreaItemCedulaRural").hide("slow");
                $("#divDescricaoItemCedulaRural").show("slow");
                $("#labelDescricao").text("Outros Insumos:*");
                break;
            case ETipoDescricaoItemCedulaRural.INSTALAÇÃO_DE:
                $("#divAreaItemCedulaRural").hide("slow");
                $("#divDescricaoItemCedulaRural").show("slow");
                $("#labelDescricao").text("Instalação De:*");
                break;
            case ETipoDescricaoItemCedulaRural.REFORMA_DE:
                $("#divAreaItemCedulaRural").show("slow");
                $("#divDescricaoItemCedulaRural").show("slow");
                $("#labelDescricao").text("Reforma De:*");
                break;
            default:
                $("#divAreaItemCedulaRural").hide("slow");
                $("#divDescricaoItemCedulaRural").hide("slow");

                if (Number($("#TipoFinalidadeID").val()) === 3)
                    $("#divCultura").show("slow");

                if (Number($("#TipoFinalidadeID").val()) === 2)
                    $("#divTipoFinalidadeCedulaRural").show("slow");

                $("#labelDescricao").text("");
                break;
        }
    });
    $(document).on("change", "#CulturaID", function () {
        if (verificaValor(this.value)) {
            $("#divAreaItemCedulaRural").show("slow");
            $("#divDescricaoItemCedulaRural").hide("slow");
            $("#divTipoDescricaoValorID").hide("slow");

        } else {
            $("#divAreaItemCedulaRural").hide("slow");
            $("#divTipoDescricaoValorID").show("slow");
            $("#Area").val("");
        }
    });
    $(document).on("change", "#UnidadeFederativaID", function () {
        var selectedUF = $(this).val();

        if (verificaValor(selectedUF)) {
            $.get(window.contentRoot + "Municipio/ObterPorUnidadeFederativaID", { unidadeFederativaID: selectedUF }).success(function (data) {
                $("#MunicipioID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
            });
        }
    });
    $(document).on("change", "#TodasTiposServicoFinalidadeID", function () {
        if ($(this).is(":checked"))
            $("#TiposServicoFinalidadeID").select2("val", tiposServicos);
        else
            $("#TiposServicoFinalidadeID").select2("val", "");
    });
    $(document).on("change", "#LatitudePropriedadeRural, #LongitudePropriedadeRural", function () {
        var latitude = $("#LatitudePropriedadeRural").val();
        var longitude = $("#LongitudePropriedadeRural").val();

        if (verificaValor(latitude) && verificaValor(longitude))
            atualizarMarcadorMapaPropriedadeRural(latitude, longitude);
        else
            limparMapaPropriedadeRural();
    });

    $(document).on("change", "#LatitudeMaps, #LongitudeMaps", function () {
        var latitude = $("#LatitudeMaps").val();
        var longitude = $("#LongitudeMaps").val();

        if (verificaValor(latitude) && verificaValor(longitude))
            atualizarMarcadorMapaEndereco(latitude, longitude);
        else
            limparMapaEndereco();
    });

}(window.jQuery, window, document));

function liberarCepDadosObraServico() {
    $("#Cep").val("");
    $("#dvEndereco").empty();
    $("#btnLiberarCep").addClass("hide");
    $("#Cep").prop("readonly", false);
    $("#btnPesquisarCep").prop("disabled", false);
    $("#btnsalvarendereco").addClass("hide");
}
function bindFormDadosObraServico(form) {
    var $form = verificaValor(form) ? $("#" + form) : $("#formSalvar");
    $form.unbind();
    $form.data("validator", null);
    $.validator.unobtrusive.parse(document);
    $form.validate($form.data("unobtrusiveValidation").options);
}
function carregaModalItemCedulaRural() {
    bindFormDadosObraServico("frmItemCedulaRural");
    $("#modalbodyitemcedularural").find("select").select2();
    $("#Area").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 18, centsLimit: 2, thousandsSeparator: "", centsSeparator: "," });
    $("#modalItemCedulaRural").modal("show");
}
function prepararModalEndereco() {
    $("#btnLiberarCep").removeClass("hide");
    $("#Cep").prop("readonly", true);
    $("#btnPesquisarCep").prop("disabled", true);
    $("#dvEndereco").find("select").select2();
    $(".decimal").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 4, centsLimit: 2, thousandsSeparator: "", centsSeparator: "," });
    $("#btnsalvarendereco").removeClass("hide");
    bindFormDadosObraServico("frmEnderecoObraServico");
    $("#frmEnderecoObraServico").find(".field-validation-error").text("");
}
function iniciarMapaPropriedadeRural() {
    var latitudePropriedadeRural = $("#LatitudePropriedadeRural").val();
    var longitudePropriedadeRural = $("#LongitudePropriedadeRural").val();

    const latitude = verificaValor(latitudePropriedadeRural) ? parseFloat(latitudePropriedadeRural.replace(",", ".")) : -20.481898212433265;
    const longitude = verificaValor(longitudePropriedadeRural) ? parseFloat(longitudePropriedadeRural.replace(",", ".")) : -54.62695724215763;
    const latitudeLongitude = { lat: latitude, lng: longitude };
    const mapOptions = { center: latitudeLongitude, zoom: !verificaValor(latitudePropriedadeRural) ? 5 : zoomMarcadorMapaPropriedadeRural, streetViewControl: false };

    mapaPropriedadeRural = new google.maps.Map(document.getElementById("mapaPropriedadeRural"), mapOptions);
    mapaPropriedadeRural.addListener("click", function (e) {
        limparMapaPropriedadeRural();

        $("#LatitudePropriedadeRural").val(e.latLng.lat().toFixed(7));
        $("#LongitudePropriedadeRural").val(e.latLng.lng().toFixed(7));
        marcadoresMapaPropriedadeRural.push(new google.maps.Marker({ position: e.latLng, map: mapaPropriedadeRural }));
    });

    if (verificaValor(latitudePropriedadeRural))
        marcadoresMapaPropriedadeRural.push(new google.maps.Marker({ position: latitudeLongitude, map: mapaPropriedadeRural }));
}
function atualizarMarcadorMapaPropriedadeRural(latitude, longitude) {
    limparMapaPropriedadeRural();

    var latLng = new google.maps.LatLng(Number(latitude), Number(longitude));
    marcadoresMapaPropriedadeRural.push(new google.maps.Marker({ position: latLng, map: mapaPropriedadeRural }));

    mapaPropriedadeRural.setCenter(latLng);
    mapaPropriedadeRural.setZoom(zoomMarcadorMapaPropriedadeRural);
}
function limparMapaPropriedadeRural() {
    marcadoresMapaPropriedadeRural.forEach(marcador => {
        marcador.setMap(null);
    });
    marcadoresMapaPropriedadeRural = [];
}


function iniciarMapaEndereco() {
    var latitudeMaps = $("#LatitudeMaps").val();
    var longitudeMaps = $("#LongitudeMaps").val();

    const latitude = verificaValor(latitudeMaps) ? parseFloat(latitudeMaps.replace(",", ".")) : -20.481898212433265;
    const longitude = verificaValor(longitudeMaps) ? parseFloat(longitudeMaps.replace(",", ".")) : -54.62695724215763;
    const latitudeLongitude = { lat: latitude, lng: longitude };
    const mapOptions = { center: latitudeLongitude, zoom: !verificaValor(latitudeMaps) ? 5 : zoomMarcadorMapaEndereco, streetViewControl: false };

    mapaEndereco = new google.maps.Map(document.getElementById("mapaEndereco"), mapOptions);
    mapaEndereco.addListener("click", function (e) {
        limparMapaEndereco();

        $("#LatitudeMaps").val(e.latLng.lat().toFixed(7));
        $("#LongitudeMaps").val(e.latLng.lng().toFixed(7));
        marcadoresMapaEndereco.push(new google.maps.Marker({ position: e.latLng, map: mapaEndereco }));
    });

    if (verificaValor(latitudeMaps))
        marcadoresMapaEndereco.push(new google.maps.Marker({ position: latitudeLongitude, map: mapaEndereco }));
}
function atualizarMarcadorMapaEndereco(latitude, longitude) {
    limparMapaEndereco();

    var latLng = new google.maps.LatLng(Number(latitude), Number(longitude));
    marcadoresMapaEndereco.push(new google.maps.Marker({ position: latLng, map: mapaEndereco }));

    mapaEndereco.setCenter(latLng);
    mapaEndereco.setZoom(zoomMarcadorMapaEndereco);
}
function limparMapaEndereco() {
    marcadoresMapaEndereco.forEach(marcador => {
        marcador.setMap(null);
    });
    marcadoresMapaEndereco = [];
}

function carregarModalCoordenada() {

    bindFormDadosObraServico('frmMapsEndereco');
    iniciarMapaEndereco();

    $("#LatitudeMaps, #LongitudeMaps").mask("-99.99?99999");
    $("#modalMapsEndereco").modal("show");

}