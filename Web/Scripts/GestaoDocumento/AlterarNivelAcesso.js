(function ($, window, document) {
    $(function () {
        $("#PermiteConsultaExterna, #ExibirNoAcessoRapido").bootstrapSwitch();
    });

    $(document).on("hide.bs.modal", "#modalAdicionarNivelAcesso", function () {
        limparAlertDismissible();
        $("#GrupoPerfilValorID", "#formAdicionarNivelAcesso").select2("val", "");
        $("#divPerfisGrupoAcesso").empty();
    });
    $(document).on("change", "#GrupoPerfilValorID", function () {
        $("#divPerfisGrupoAcesso").empty();

        if (!verificaValor(this.value)) return;

        $("#divPerfisGrupoAcesso").load(window.contentRoot + "GeDoc/ObterPerfisPorGrupoAcessoAlterarNivelAcesso", { grupoPerfilValorID: this.value }, function () {
            $("#TodosOsPerfis").bootstrapSwitch();
        });
    });
    $(document).on("switchChange.bootstrapSwitch", "#TodosOsPerfis", function (event, state) {
        if (state) {
            $("input[name='PerfisSelecionados']").prop("checked", true);
            $(".btncheckboxperfil").addClass("active");
            return;
        }

        $("input[name='PerfisSelecionados']").prop("checked", false);
        $(".btncheckboxperfil").removeClass("active");
    });
    $(document).on("change", "input[name='PerfisSelecionados']", function () {
        if ($("input[name='PerfisSelecionados']:checked").length > 0) return;

        $("#TodosOsPerfis").bootstrapSwitch("state", false);
    });
}(window.jQuery, window, document));

function fecharModalAdicionarNivelAcesso() {
    inicializarComponentes();
    $("#modalAdicionarNivelAcesso").modal("hide");
}