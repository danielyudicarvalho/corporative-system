(function ($, document) {

    $(function () {
        $("#NumeroAR").mask("aa 99999999 9 aa");
        $("#FoiEnviadoAoCadin").bootstrapSwitch();
    });

    $(document).on("focusout", "#NumeroAR", function () {
        this.value = this.value.toLocaleUpperCase();
    });
    $(document).on("switchChange.bootstrapSwitch", "#FoiEnviadoAoCadin", function (event, state) {
        if (state)
            $("#dvCadin").show("slow");
        else
            $("#dvCadin").hide("slow");
    });
    $(document).on("click", "#btnSalvarAvancar", function () {
        if (!$("#FoiEnviadoAoCadin").bootstrapSwitch("state"))
            $("#NumeroAR, #DataPostagemAR, #DataRecebimentoAR, #DataEnvio, #DataInclusao, #DataSuspensao, #DataReativacao").val("");

        $("#formCadin").submit();
    });
}(window.jQuery, document));