//$('.accordionfiltro').find(".collapse").collapse('hide');
//habilitarbtnpesquisa($('.accordionfiltro'));

$.fn.select2.defaults.set("language", "pt-BR");
$.fn.select2.defaults.set("theme", "bootstrap");
$.fn.select2.defaults.set("placeholder", "Selecione...");
$.fn.select2.defaults.set("allowClear", true);
$.fn.bootstrapSwitch.defaults = {
    state: true,
    size: "mini",
    animate: true,
    disabled: false,
    readonly: false,
    indeterminate: false,
    inverse: false,
    radioAllOff: false,
    onColor: "primary",
    offColor: "default",
    onText: "SIM",
    offText: "NÃO",
    labelText: "&nbsp;",
    handleWidth: "auto",
    labelWidth: "auto",
    baseClass: "bootstrap-switch",
    wrapperClass: "wrapper",
    onInit: function () { },
    onSwitchChange: function () { }
};
bootbox.setDefaults({ locale: "br" });