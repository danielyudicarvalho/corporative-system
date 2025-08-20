(function ($, window, document) {
    $(function () {
        $("#RetornarParaCotacao").bootstrapSwitch();
    });

    $("#RetornarParaCotacao").on("switchChange.bootstrapSwitch", function (event, state) {
        if (state) {
            $("#divOpcao").hide("slow");
            $("#divJustificativa").show("slow");
        } else {
            $("#divJustificativa").hide("slow");
            $("#divOpcao").show("slow");
        }
    });
}(window.jQuery, window, document));