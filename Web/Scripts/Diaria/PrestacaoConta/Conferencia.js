(function ($, window, document) {
    $(function () {
        $("#NumeroProtocolo").mask("9999/999999-9");
        $("#CPFBeneficiario").mask("999.999.999-99");
        inicializarComponentes();
    });

    $(document).on("change", "#ConfirmarTodasDiaria", function () {
        var input = $("input[class='ckbConfirmarPrestacao']");
        input.prop("checked", $(this).is(":checked"));

        if ($(this).is(":checked"))
            input.parent().addClass("active");
        else
            input.parent().removeClass("active");
    });
    $(document).on("click", "#btnConfirmar", function () {
        if ($("input[class='ckbConfirmarPrestacao']:checked").length <= 0) {
            bootbox.alert("Selecione ao menos uma solicitação de diária para confirmar a prestação de contas!");
            return;
        }
        var mensagem = $("input[class='ckbConfirmarPrestacao']:checked").length > 1 ? " as prestações" : " a prestação";
        bootbox.confirm("Deseja realmente confirmar" + mensagem + "?", function (result) {
            if (result) $("#formConfirmarPrestacaoConta").submit();
        });
    });
    $(document).on("click", ".confirmarRefazer", function (e) {
        e.preventDefault();

        $("#Id", "#frmConfirmarRefazer").val($(this).data("id"));
        $("#Beneficiario", "#frmConfirmarRefazer").text($(this).data("beneficiario"));
        $("#NumeroProtocoloFormatado", "#frmConfirmarRefazer").text($(this).data("protocolo"));
        $("#Conferencia", "#frmConfirmarRefazer").select2("val", "");
        $("#Observacao", "#frmConfirmarRefazer").val("");
        $("#modal-confirmar-refazer").modal("show");
    });

}(window.jQuery, window, document));


function fecharModalConfirmarRefazer() {
    inicializarComponentes();
    $("#modal-confirmar-refazer").modal("hide");
}