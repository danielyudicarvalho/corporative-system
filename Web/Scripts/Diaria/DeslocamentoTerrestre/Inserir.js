(function ($, window, document) {

    $(document).on("change", "#UFOrigemID", function () {
        carregarMunicipioPorUF(this.value, $("#MunicipioOrigemID"));
    });
    $(document).on("change", "#UFDestinoID", function () {
        carregarMunicipioPorUF(this.value, $("#MunicipioDestinoID"));
    });
}(window.jQuery, window, document));

function carregarMunicipioPorUF(uf, dropMunicipio) {
    dropMunicipio.prop("disabled", !verificaValor(uf));

    if (!verificaValor(uf)) {
        dropMunicipio.empty();
        dropMunicipio.select2("val", "");
    }
    else {
        $.get(window.contentRoot + "DiariaDeslocamentoTerrestre/ObterMunicipiosPorUF", { uf: uf }).success(function (data) {
            dropMunicipio.empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
        });
    }
}