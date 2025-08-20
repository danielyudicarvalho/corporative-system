$(document).on('ready', function () {

    //if ($('#Descricao')) {
    //    $('#Descricao').ckeditor();
    //    $('input[type=submit]').bind('click',
    //        function() {
    //            $('#Descricao').ckeditorGet().updateElement();
    //        });
    //}

    $("#Arquivo").fileinput(
        {
            language: "pt-BR",
            maxFileCount: 1,
            uploadUrl: contentRoot +"ReuniaoConvocado/Upload",
            showUpload: true,
            showRemove: true,
            //required: true,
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