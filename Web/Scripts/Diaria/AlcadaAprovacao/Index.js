(function ($, window, document) {
    $(function () {
        $("#CargoID").select2({
            placeholder: "Selecione um cargo",
            allowClear: true,
            minimumInputLength: 3,
            language: "pt-BR",
            ajax: {
                url: contentRoot + "DiariaAlcadaAprovacao/ObterCargosAtivosSelect2",
                dataType: "json",
                delay: 1500,
                data: function (params) { return { q: params.term, page: params.page }; },
                processResults: function (data) { return { results: data }; },
                cache: true
            }
        });
    });

    $(document).on("shown.bs.modal", "#modalInserirAutorizador", function () {
        $.get(window.contentRoot + "DiariaAlcadaAprovacao/ObterCargoAutorizadorAtual").success(function (data) {
            var divAutorizadorAtual = $("#divAutorizadorAtual");

            if (verificaValor(data)) {
                $("#divCargoAutorizadorAtual").html(data);
                divAutorizadorAtual.show("slow");
            } else
                divAutorizadorAtual.hide("slow");
        });
    });
    $(document).on("hide.bs.modal", "#modalInserirAutorizador", function () {
        $("#CargoID", "#formModalInserirAutorizador").select2("val", null);
    });
}(window.jQuery, window, document));

function finalizarInserirAutorizador() {
    $("#modalInserirAutorizador").modal("hide");
}