(function ($, window, document) {

    $(function () {
        $("#CnpjEmpresaContratada").mask("99.999.999/9999-99");
        $("#NomeEmpresaContratada").change();
        $("#EmpresaContratadaID").rules('add', { required: false });
    });

    $("#NomeEmpresaContratada, #RazaoSocialEmpresaContratada").on("change", function () {
        obrigarInformarCampos($("#NomeEmpresaContratada").val(), $("#RazaoSocialEmpresaContratada").val());
    });
    $("#TipoRegistroVisto").on("change", function () {
        if (verificaValor(this.value)) {
            if (Number(this.value) === 1) {
                $("#NumeroVistoEmpresaContratada").val("");
                $("#divVistoContratada").hide("slow");
                $("#divRegistroContratada").show("slow");
            } else {
                $("#NumeroRegistroEmpresaContratada").val("");
                $("#divRegistroContratada").hide("slow");
                $("#divVistoContratada").show("slow");
            }
        } else {
            $("#NumeroVistoEmpresaContratada, #NumeroRegistroEmpresaContratada").val("");
            $("#divVistoContratada, #divRegistroContratada").hide("slow");
        }
    });
}(window.jQuery, window, document));

function obrigarInformarCampos(nomeEmpresaContratada, razaoSocialEmpresaContratada) {
    var campoObrigatorio = verificaValor(nomeEmpresaContratada) || verificaValor(razaoSocialEmpresaContratada);
    $("#TipoRegistroVisto, #NumeroRegistroEmpresaContratada, #NumeroVistoEmpresaContratada").prop("required", campoObrigatorio);
    $(".labelCampoObrigatorio>span").remove();

    if (campoObrigatorio)
        $(".labelCampoObrigatorio").append('<span style="color: red;" data-toggle="tooltip" data-placement="top" title="" data-original-title="É obrigatório o preenchimento dos campos marcados com *"> *</span>');

    rebindForm("#formEmpresaContratada");
}