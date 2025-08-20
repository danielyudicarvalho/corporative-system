(function ($, window, document) {

    $(document).on("change", "#AreaID", function () {
        var areaFilhaID = $("#AreaFilhaID");
        areaFilhaID.prop("disabled", true);
        areaFilhaID.empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: [] }).select2("val", "");
        if (!verificaValor(this.value)) return;

        $.get(contentRoot + "ConsultaTarefa/ObterAreasFilhas", { areaID: this.value }, function (data) {
            $.each(data, function (indice, area) {
                areaFilhaID.append($('<option/>', { value: area.Value, text: area.Text }));
            });
            areaFilhaID.prop("disabled", false);
        });
    });
    $(document).on("change", "#TipoVersaoValorID", function () {
        var versaoID = $("#VersaoID");
        versaoID.prop("disabled", true);
        versaoID.empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: [] }).select2("val", "");
        if (!verificaValor(this.value)) return;

        $.get(contentRoot + "AnotacaoTarefa/ObterVersaoPorTipo", { versao: this.value }, function (data) {
            versaoID.select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
            versaoID.prop("disabled", false);
        });
    });
}(window.jQuery, window, document));