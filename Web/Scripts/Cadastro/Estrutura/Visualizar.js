(function ($, window, document) {

    $(document).on("click", "#btnNovoIntegante", function () {
        if ($(this).hasClass("disabled")) return;

        $("#EstruturaBasicaID", "#frmIntegrante").val($(this).data("id"));
        $("#NumeroDecisao", "#frmIntegrante").val("");

        $("#PessoaID", "#frmIntegrante").select2({
            language: "pt-BR",
            placeholder: "Pesquise informando o CPF, Nome, Número de Registro ou Número de Visto",
            allowClear: true,
            minimumInputLength: 3,
            ajax: {
                url: contentRoot + "EstruturaBasica/ObterPessoaPorCpfOuNomeSelect2",
                dataType: 'json',
                delay: 500,
                data: function (params) {
                    return { q: params.term, page: params.page };
                },
                processResults: function (data, page) {
                    return { results: data };
                },
                cache: true
            }
        });
        $("#PessoaID", "#frmIntegrante").select2("val", "");

        $.get(contentRoot + "EstruturaBasica/ObterCargosPorAreaSelect2", { areaID: $(this).data("area-id") }).success(function (data) {
            $("#CargoID", "#frmIntegrante").empty().select2({
                language: "pt-BR",
                placeholder: "Selecione...",
                allowClear: true,
                data: data
            }).select2("val", null);
        });

        limparAlertDismissible();

        $("#integrante-modal").modal("show");
    });


    $(document).on("click", ".btnNovoSuplente", function () {
        if ($(this).hasClass("disabled")) return;

        $("#EstruturaBasicaID", "#frmSuplente").val($(this).data("id"));
        $("#EstruturaBasicaPessoaEfetivaID", "#frmSuplente").val($(this).data("efetivo-id"));
        $("#NumeroDecisao", "#frmSuplente").val("");

        $("#PessoaID", "#frmSuplente").select2({
            language: "pt-BR",
            placeholder: "Pesquise informando o CPF, Nome, Número de Registro ou Número de Visto",
            allowClear: true,
            minimumInputLength: 3,
            ajax: {
                url: contentRoot + "EstruturaBasica/ObterPessoaPorCpfOuNomeSelect2",
                dataType: 'json',
                delay: 500,
                data: function (params) {
                    return { q: params.term, page: params.page };
                },
                processResults: function (data, page) {
                    return { results: data };
                },
                cache: true
            }
        });

        limparAlertDismissible();

        $("#suplente-modal").modal("show");
    });



}(window.jQuery, window, document));


function finalizarIntegrante() {
    $("#integrante-modal").modal("hide");
}

function finalizarSuplente() {
    $("#suplente-modal").modal("hide");
}