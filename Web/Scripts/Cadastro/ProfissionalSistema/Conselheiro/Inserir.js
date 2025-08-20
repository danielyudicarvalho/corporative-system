(function ($, window, document) {
    $(function () {
        $("#Cpf").mask("999.999.999-99");

        if ($("#frmCadConselheiro").length > 0) {
            configurarCalendario($("#DataInicioMandato"));
            rebindForm("#frmCadConselheiro");
        }
    });

    $(document).on("change", "#ModalidadeCursoValorID", function () {
        $("#AreaID").empty();

        if (verificaValor(this.value)) {
            $.get(window.contentRoot + "Conselheiro/ObterAreasPorModalidade", { modalidadeID: this.value }).success(function (data) {
                $("#AreaID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");

                if (data.length === 1) $("#AreaID").select2("val", data[0].id);
            });
        }
    });
    $(document).on("change", "#CalendarioRenovacaoTercoID", function () {
        var select = $("#PessoaJuridicaID");
        select.empty();
        select.prop("disabled", true);
        select.select2().select2("val", "");

        if (!verificaValor(this.value)) return;

        $.get(window.contentRoot + "Conselheiro/ObterInstituicoesDeEnsinoComEntidadesDeClasseSelect2", { calendarioRenovacaoTercoID: this.value }).success(function (data) {
            select.prop("disabled", false);
            select.select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
        });
    });
}(window.jQuery, window, document));

function configurar() {
    $("#resultadoPesquisa").find("select").select2();

    if ($("#DataInicioMandato").length > 0)
        configurarCalendario($("#DataInicioMandato"));

    if ($("#frmCadConselheiro").length > 0)
        rebindForm("#frmCadConselheiro");
}