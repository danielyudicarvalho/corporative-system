(function ($, window, document) {
    $(function () {
        $("#AreaOrigemID").select2({
            placeholder: "Selecione uma Área de origem informando a sigla ou a descrição",
            allowClear: true,
            minimumInputLength: 3,
            language: "pt-BR",
            ajax: {
                url: window.contentRoot + "ConsultaTarefa/Select2QueryObterAreasOrigemDestino",
                dataType: "json",
                delay: 1500,
                data: function (params) { return { q: params.term, page: params.page, campoFiltro: verificaValor($("#AreaFilhaDestinoID").select2("val")) ? $("#AreaFilhaDestinoID").select2("val") : $("#AreaDestinoID").select2("val") }; },
                processResults: function (data) { return { results: data }; },
                cache: true
            }
        });
        $("#TarefaID").trigger("blur");
    });

    $(document).on("change", "#AreaDestinoID", function () {
        $("#AreaFilhaDestinoID").empty();
        $("#AreaFilhaDestinoID").prop("disabled", true);
        $("#AreaOrigemID").select2("val", "");
        $("#AreaOrigemID").prop("disabled", true);

        if (verificaValor(this.value)) {
            $.get(window.contentRoot + "ConsultaTarefa/ObterAreasFilhasDestino", { areaID: this.value }).success(function (data) {
                $("#AreaFilhaDestinoID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
                if (data.length > 0) $("#AreaFilhaDestinoID").prop("disabled", false);
            });

            $("#AreaOrigemID").prop("disabled", false);
        }
            
    });
    $(document).on("blur", "#TarefaID", function () {
        var labelAreaDestino = $("#labelAreaDestino");

        if (!verificaValor(this.value)) {
            var span = '<span style="color: red;" data-toggle="tooltip" data-placement="top" title="" data-original-title="É obrigatório o preenchimento dos campos marcados com *"> *</span>';

            labelAreaDestino.html("Área Destino: " + span);
            $("#AreaDestinoID").prop("required", true);
        }
        else {
            labelAreaDestino.html("Área Destino:");
            $("#AreaDestinoID").prop("required", false);
        }
    });
}(window.jQuery, window, document));