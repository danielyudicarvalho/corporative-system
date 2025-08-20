(function ($, document) {

    $(function () {
        $("#FoiEnviadoParaProtesto").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
    });

    $(document).on("switchChange.bootstrapSwitch", "#FoiEnviadoParaProtesto", function (event, state) {
        if (state)
            $("#divProtesto").show("slow");
        else
            $("#divProtesto").hide("slow");
    });
    $(document).on("click", "#btnSalvarAvancar", function () {
        if (!$("#FoiEnviadoParaProtesto").bootstrapSwitch("state")) {
            $("#DataEnvio").val("");
            $("#DataProtesto").val("");
            $("#CartorioID").select2("val", "");
        }

        $("#formInformacaoProtesto").submit();
    });

    $(document).on("show.bs.modal", "#cartorio-modal", function () {
        $("#Nome", "#frmCartorio").val("");
        limparAlertDismissible();
    });

    $(document).on("click", "#btnCartorio", function () {
        if ($(this).hasClass("disabled")) return;
        $("#cartorio-modal").modal("show");
    });

}(window.jQuery, document));

function finalizarCadastroCartorio() {
    $("#cartorio-modal").modal("hide");
    Mensagem({
        texto: "Cartório cadastrado com sucesso!",
        tipo: "info",
        okbutton: false,
        dialog: false
    });

    $.get(contentRoot + "DividaAtivaAdministrativa/ObterCartoriosSelec2").success(function (data) {
        $("#CartorioID").empty()
            .select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data })
            .select2("val", "");
    });
}