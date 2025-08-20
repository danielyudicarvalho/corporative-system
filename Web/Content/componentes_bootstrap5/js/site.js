window.naoBloquear = false;
$.fn.select2.defaults.set("language", "pt-BR");
$.fn.select2.defaults.set("theme", "bootstrap-5");
$.fn.select2.defaults.set("placeholder", "Selecione...");
$.fn.select2.defaults.set("allowClear", true);
toastr.options.timeOut = 10000;
toastr.options.closeButton = true;
toastr.options.newestOnTop = true;
toastr.options.progressBar = true;
bootbox.setDefaults({ locale: "br" });

$("select").select2();
$(".dropdown-toggle").dropdownHover();
ativarPopoverTooltipConfirmModal();

new bootstrap.Popover($(".navbarversao"), {
    html: true,
    trigger: "hover",
    title: "Info. versão",
    placement: "bottom",
    container: "body",
    content: function () {
        return $("#informacoesVersao").html();
    }
});

$.ajaxSetup({
    error: function (xmlHttpRequest, textStatus, errorThrown) {
        try {
            JSON.parse(xmlHttpRequest.responseText).forEach(function (m) {
                var tipoMensagem = m.Tipo === 4 || m.Tipo === 5 ? "error" : m.Tipo === 2 ? "success" : m.Tipo === 1 ? "info" : "warning";
                toastr[tipoMensagem](m.Texto);
            });
        } catch (e) {
            toastr["error"](errorThrown);
        }
    }
});
$(document).ajaxStart(function () {
    if (!window.naoBloquear) $.blockUI();
});
$(document).ajaxStop(function () {
    $.unblockUI();
});
$(document).submit(function () {
    iniciarRequisicaoAjax();
});
$(document).on("reset", "form", function () {
    $("select").val(null).trigger("change");
    $("#resultadoPesquisa").empty();
});
$("input[type=reset]").on("click", function () {
    $("select").val(null).trigger("change");
    $("#resultadoPesquisa").empty();
});
$(document).on("click", "#dropdownMenuFuncionario", function () {
    $(".li-menu").removeClass("d-none");
    $(".li-submenu").removeClass("d-none");
});
$(document).on("hidden.bs.collapse", ".accordionfiltro", function () {
    habilitarbtnpesquisa(this);
});
$(document).on("show.bs.collapse", ".accordionfiltro", function () {
    $(this).find(".btnfiltropaneltitle").parent().remove();
});

function iniciarRequisicaoAjax() {
    if (!window.naoBloquear) {
        $.blockUI();
    }
}
function finalizarRequisicaoAjax() {
    $.unblockUI();
}
function aplicarCSSModal() {
    $("a[data-ajax-confirm]").click(function (ev) {
        var href = $(this).attr("data-ajax-url");
        if (!verificaValor(href)) href = $(this).attr("href");;

        var dataAjax = $(this).attr("data-ajax");
        var dataAjaxBegin = $(this).attr("data-ajax-begin");
        var dataAjaxComplete = $(this).attr("data-ajax-complete");
        var dataAjaxMethod = $(this).attr("data-ajax-method");
        var dataAjaxLoading = $(this).attr("data-ajax-loading");
        var dataAjaxMode = $(this).attr("data-ajax-mode");
        var dataAjaxUpdate = $(this).attr("data-ajax-update");
        var dataAjaxSucccess = $(this).attr("data-ajax-success");
        var dataAjaxFailure = $(this).attr("data-ajax-failure");

        bootbox.confirm($(this).data("ajax-confirm"), function (result) {
            if (!result) return;

            if (!$("#dataConfirmOK").length)
                $("body").append('<a style="display: none;" id="dataConfirmOK"></a>');

            $("#dataConfirmOK").attr("href", href);
            $("#dataConfirmOK").attr("data-ajax-url", href);
            $("#dataConfirmOK").attr("data-ajax", dataAjax);
            $("#dataConfirmOK").attr("data-ajax-begin", dataAjaxBegin);
            $("#dataConfirmOK").attr("data-ajax-complete", dataAjaxComplete);
            $("#dataConfirmOK").attr("data-ajax-method", dataAjaxMethod);
            $("#dataConfirmOK").attr("data-ajax-loading", dataAjaxLoading);
            $("#dataConfirmOK").attr("data-ajax-mode", dataAjaxMode);
            $("#dataConfirmOK").attr("data-ajax-update", dataAjaxUpdate);
            $("#dataConfirmOK").attr("data-ajax-success", dataAjaxSucccess);
            $("#dataConfirmOK").attr("data-ajax-failure", dataAjaxFailure);
            $("#dataConfirmOK").click();
        });

        return false;
    });
}
function alertMensagens(data) {
    try {
        JSON.parse(data.responseText).forEach(function (m) {
            var tipoMensagem = m.Tipo === 4 || m.Tipo === 5 ? "error" : m.Tipo === 2 ? "success" : m.Tipo === 1 ? "info" : "warning";
            toastr[tipoMensagem](m.Texto);
        });
    } catch (e) {
    }
}
function rebindForm(form) {
    try {
        var $form = $(form);
        $form.unbind();
        $form.data("validator", null);
        $(".field-validation-error").html("");

        if ($.validator === undefined || $.validator.unobtrusive === undefined) return;

        $.validator.unobtrusive.parse(document);
        // Re add validation with changes
        $form.validate($form.data("unobtrusiveValidation").options);
    } catch (e) {
    }
}
function verificaValor(valor) {
    return valor != "" && valor != null && valor != undefined;
}
function configurarCalendario(campoData) {
    configurarCalendarioComLimiteDataInicialFinal(campoData, null, null);
}
function configurarCalendarioComLimiteDataFinal(campoData, dataLimiteFinal) {
    configurarCalendarioComLimiteDataInicialFinal(campoData, null, dataLimiteFinal);
}
function configurarCalendarioComLimiteDataInicial(campoData, dataLimiteInicial) {
    configurarCalendarioComLimiteDataInicialFinal(campoData, dataLimiteInicial, null);
}
function configurarCalendarioComLimiteDataInicialFinal(campoData, dataLimiteInicial, dataLimiteFinal) {
    try {
        var idDiv = "#dv" + campoData[0].id;
        var divId = "dv" + campoData[0].id;
        var valmsg = $("[data-valmsg-for='" + campoData[0].id + "'] > span");
        var mascara = "99/99/9999";

        if ($(idDiv).length === 0) {
            $('<div id="' + divId + '" class="input-group"><label class="input-group-text" for="' + campoData[0].id + '"><i class="bi bi-calendar-check-fill"></i></label></div>').insertBefore(campoData).closest(".controls");
            campoData.prependTo($(idDiv));
        }

        campoData.datepicker({
            language: "pt-BR",
            format: "dd/mm/yyyy",
            forceParse: false,
            autoclose: true,
            todayHighlight: true,
            todayBtn: "linked",
            startDate: dataLimiteInicial,
            endDate: dataLimiteFinal
        }).on("hide", function (ev) {
            if (!verificaValor(campoData[0].value.replace(/\D/g, "")))
                campoData.inputmask(mascara);
            else
                valmsg.remove();
        }).on("changeDate", function (ev) {
            if (!verificaValor(campoData[0].value.replace(/\D/g, "")))
                campoData.inputmask(mascara);
            else
                valmsg.remove();
        }).on("clearDate", function (ev) {
            if (!verificaValor(campoData[0].value.replace(/\D/g, "")))
                campoData.inputmask(mascara);
            else
                valmsg.remove();
        });

        campoData.on("focus", function (ev) {
            campoData.inputmask(mascara);
        });

        campoData.removeAttr("data-val-date");
        if (verificaValor(campoData[0].value.replace(/\D/g, "")))
            campoData.inputmask(mascara);
    } catch (e) {
    }
}
function ativarPopoverTooltipConfirmModal() {
    aplicarCSSModal();

    var tooltipTriggerList = [].slice.call(document.querySelectorAll('.btnTooltip'));
    tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl, { boundary: document.body });
    });

    tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toogle="tooltip"]'));
    tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl, { boundary: document.body });
    });

    var popoverTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toogle="popover"]'));
    popoverTriggerList.map(function (popoverTriggerEl) {
        return new bootstrap.Popover(popoverTriggerEl, { html: true });
    });
}
function removerAcentos(palavra) {
    var com_acento = "áàãâäéèêëíìîïóòõôöúùûüçÁÀÃÂÄÉÈÊËÍÌÎÏÓÒÕÖÔÚÙÛÜÇ";
    var sem_acento = "aaaaaeeeeiiiiooooouuuucAAAAAEEEEIIIIOOOOOUUUUC";
    var nova = "";

    for (var i = 0; i < palavra.length; i++) {
        if (com_acento.search(palavra.substr(i, 1)) >= 0) {
            nova += sem_acento.substr(com_acento.search(palavra.substr(i, 1)), 1);
        }
        else
            nova += palavra.substr(i, 1);
    }

    return nova;
}
function pesquisarMenu() {
    $(".li-menu").removeClass("d-none");
    $(".li-submenu").removeClass("d-none");

    if (!$("[aria-labelledby='dropdownMenuFuncionario']").hasClass("show"))
        bootstrap.Dropdown.getOrCreateInstance($("#dropdownMenuFuncionario")).toggle();

    var filtro = removerAcentos($("#inputPesquisaMenu").val().toUpperCase());

    $(".li-menu").each(function () {
        var submenu = $(this).find(".li-submenu");
        var amenu = $(this).find("a:first");

        if (removerAcentos(amenu.text().toUpperCase()).indexOf(filtro) > -1) {
            $(this).removeClass("d-none");
            submenu.each(function () {
                $(this).removeClass("d-none");
            });
        }
        else {
            submenu.each(function () {
                var asubmenu = $(this).find("a:first");
                if (removerAcentos(asubmenu.text().toUpperCase()).indexOf(filtro) > -1)
                    $(this).removeClass("d-none");
                else
                    $(this).addClass("d-none");
            });

            if (submenu.length === $(this).find(".li-submenu.d-none").length)
                $(this).addClass("d-none");
            else
                $(this).removeClass("d-none");
        }
    });
}
function habilitarbtnpesquisa(acordion) {
    if ($(acordion).hasClass("habilitarbotaofiltro")) {
        var form = $(acordion).find("form:first").attr("id");
        $(acordion).append('<div class="m-2"><button class="btn btn-primary btnfiltropaneltitle" type="button" onclick="$(\'#' + form + '\').submit();">Pesquisar</button> <button class="btn btn-secondary btnfiltropaneltitle" type="button" onclick="$(\'#' + form + '\').get(0).reset();">Limpar Pesquisa</button></div>');
    }
}
function removerMascara(valor) {
    if (!verificaValor(valor)) return valor;

    valor = replaceAll(valor, "_", "");
    valor = replaceAll(valor, "-", "");
    valor = replaceAll(valor, "/", "");
    valor = replaceAll(valor, ".", "");
    return valor;
}
function replaceAll(str, needle, replacement) {
    return str.split(needle).join(replacement);
}