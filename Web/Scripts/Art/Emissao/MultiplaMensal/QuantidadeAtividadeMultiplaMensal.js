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

(function ($, window, document) {
    $(function () {
        Globalize.culture("pt-BR");
    });
}(window.jQuery, window, document));

function finalizarInserirQuantidade() {
    inicializarComponentes();
    $("#quantidade-modal").modal("hide");
}
function adicionarQuantidade(artID, contratanteArtID) {
    $("#dvResultado").load(window.contentRoot + "ArtMultiplaMensal/AdicionarQuantidade", { artID: artID, contratanteArtID: contratanteArtID }, function () {
        carregar();
        $("#quantidade-modal").modal("show");
    });
}
function carregar() {
    $(".decimal").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 18, centsLimit: 4, thousandsSeparator: ".", centsSeparator: "," });
    rebindForm("#frmQuantidadeModal");
}