(function ($, window, document) {
    $(function () {
    });

    $(document).on("change", "#AreaPaiID", function () {
        $("#AreaID").empty().select2("val", "");
        $("#AreaID").prop("disabled", true);

        if (verificaValor(this.value)) {
            $.get(contentRoot + "RamalGestaoPessoal/ObterAreasFilhas", { id: this.value }).success(function (areas) {
                if (verificaValor(areas) && areas.length > 0) {
                    $("#AreaID").select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: areas }).select2("val", "");
                    $("#AreaID").prop("disabled", false);
                } else
                    $("#AreaID").select2({ language: "pt-BR", placeholder: "Não existem áreas filhas para a área pai informada.", allowClear: true, data: [] }).select2("val", "");
            });
        }
        else {
            $.get(contentRoot + "RamalGestaoPessoal/ObterAreasAtivas", { id: this.value }).success(function (areas) {
                $("#AreaID").select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: areas }).select2("val", "");
                $("#AreaID").prop("disabled", false);
            });
        }
    });
}(window.jQuery, window, document));