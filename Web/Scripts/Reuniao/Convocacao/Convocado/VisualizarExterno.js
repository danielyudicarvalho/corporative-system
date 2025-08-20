$(document).on('ready', function () {
    $("#Arquivo").fileinput(
        {
            language: "pt-BR",
            maxFileCount: 1,
            uploadUrl: contentRoot +"ReuniaoConvocado/UploadExterno",
            showUpload: true,
            showRemove: true,
            allowedFileExtensions: ["jpg", "jpeg", "png", "gif", "pdf", "p7s"]
        });

    $(document).on("show.bs.modal", "#justificar-ausencia-modal", function () {
        $("#Justificativa", "#justificar-ausencia-modal").val("");
        limparAlertDismissible();
    });
});

function finalizarJustificativaAusencia() {
    $("#justificar-ausencia-modal").modal("hide");
}