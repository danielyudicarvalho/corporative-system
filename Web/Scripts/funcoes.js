String.prototype.replaceAll = String.prototype.replaceAll || function (needle, replacement) {
    return this.split(needle).join(replacement);
};
Number.prototype.formatMoney = function (c, d, t) {
    var n = this,
        c = isNaN(c = Math.abs(c)) ? 2 : c,
        d = d == undefined ? "." : d,
        t = t == undefined ? "," : t,
        s = n < 0 ? "-" : "",
        i = String(parseInt(n = Math.abs(Number(n) || 0).toFixed(c))),
        j = (j = i.length) > 3 ? j % 3 : 0;
    return s + (j ? i.substr(0, j) + t : "") + i.substr(j).replace(/(\d{3})(?=\d)/g, "$1" + t) + (c ? d + Math.abs(n - i).toFixed(c).slice(2) : "");
};

$(document).on("reset", "form", function () {
    $(this).find("select").each(function () {
        $(this).select2("val", "");
    });
    $("#resultadoPesquisa").empty();
});
$(document).on("change", ".select2, .select2-hidden-accessible", function () {
    if (!verificaValor(this.value)) {
        var input = $("input[name='" + this.name + "']");
        if (verificaValor(input)) {
            input.val("");
        }
    } else {
        var divSpanError = $("span[data-valmsg-for='" + this.id + "']");
        if (divSpanError.length > 0 && divSpanError.children().length > 0)
            divSpanError.children().remove();
    }
});
$("input[type=reset]").on("click", function () {

    $("#resultadoPesquisa").empty();
});
$(".accordionfiltro").on("hidden.bs.collapse", function () {
    habilitarbtnpesquisa(this);
});
$(".accordionfiltro").on("show.bs.collapse", function () {
    $(this).find(".btnfiltropaneltitle").parent().remove();
});
$(".select2-hidden-accessible").on("change", function () {
    var selected = $(this).val();
    if (verificaValor(selected)) {
        $(this).valid();
    }
});
$(".select2-hidden-accessible").on("change", function () {
    var selected = $(this).val();
    if (verificaValor(selected)) {
        $(this).valid();
    }
});
$(".fileinputuploadautomatico").on("fileloaded", function (event, file, previewId, index, reader) {
    uploadAutomaticoFileInput(this);
});
$(document).on("focus", ".inteiro", function () {
    $(this).keypress(somenteNumeros);
});
$(document).on("input", ".contadorcaracteres", function () {
    var limite = $(this).data("maxlength");
    var caracteresDigitados = $(this).val().length;
    var caracteresRestantes = limite - caracteresDigitados;
    var label = $("#Caracteres" + this.id);

    label.text("(" + caracteresRestantes + " caracteres restantes)");
});
$(document).on("click", "button[data-toggle='collapse']", function () {
    if ($(this).find("i").length <= 0) return;

    var icone = $(this).find("i").first();
    if (!$(icone).hasClass("glyphicon-th-list") && !$(icone).hasClass("glyphicon-list")) return;

    if (!$(this).hasClass("collapsed"))
        icone.addClass("rotacionar-90");
    else
        icone.removeClass("rotacionar-90");
});

function iniciarRequisicaoAjax() {
    if (!window.naoBloquear) {
        $.blockUI();
    }
}
function finalizarRequisicaoAjax() {
    $.unblockUI();
    voltarPesquisa();
    inicializarComponentes();
}
function voltarPesquisa() {

    var url = this.url ? this.url.toString() : "";

    var str2 = "paginaAtual";
    var pagina = "1";
    if (url.indexOf(str2) != -1) {
        pagina = getParameterByName(str2, url);
    }
    if ($("#PaginaAtual").length) {
        location.hash = "search";
        $("#PaginaAtual").val(pagina);
    }
}
function getParameterByName(name, url) {

    name = name.replace(/[\[]/, "\\\[").replace(/[\]]/, "\\\]");
    var regexS = "[\\?&]" + name + "=([^&#]*)";
    var regex = new RegExp(regexS);
    var results = regex.exec(url);
    if (results == null)
        return null;
    else
        return results[1];

}
function somenteNumeros(e) {
    if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
        return false;
    }
}
function error(erro) {
    if ($(".modal.fade.in").length > 0)
        $(".modal.fade.in").find(".modal-body").prepend(erro.responseText);
    else
        $(".row-fluid.body-content").prepend(erro.responseText);
}
function apenasNumeros(string) {
    var numsStr = string.replace(/[^0-9]/g, "");
    return numsStr;
}
function rebindForm(form) {
    var $form = $(form);
    if ($form.length <= 0) return;

    $form.unbind();
    $form.data("validator", null);
    $.validator.unobtrusive.parse(document);
    $(".field-validation-error").html("");

    // Re add validation with changes
    $form.validate($form.data("unobtrusiveValidation").options);
}
function Contador(self) {
    var counterContent = $("#" + self.id + "Counter > i");
    counterContent.text(Number(self.getAttribute("maxlength")) - self.value.length);
};
function Mensagem(Options) {

    $(".ModalPopUpMensagem").remove();
    // botoes
    var btClose = null, btOk = null, btCancel = null;
    // títulos padrões
    var defaultTitle = ["Alerta", "Informação", "Erro", "Sucesso", "&nbsp;"];
    var modalLabel = null; // titulo do modal
    var title = null;
    var nMensagemContainer = document.createElement("div"); // cria  div container para a mensagem
    var nMensagem = document.createElement("div");          // cria  div para mensagem
    //
    var modalDialog = document.createElement("div");
    var modalContent = document.createElement("div");
    var modalHeader = document.createElement("div");
    var modalBody = document.createElement("div");
    var modalFooter = document.createElement("div");

    var mClass = null, mTituloClass = null;                 // class para a div de mensagem
    var data = new Date();

    //Parâmetros defaults
    var defaults = {
        //modal: true,                  // modal popup        
        tipo: null, type: null,         // tipo de mensagem (alerta, aviso, erro, sucesso)    
        titulo: null, title: null,      // titulo da mensagem
        defaulttitle: true,             // seta título por default ( true or false)
        texto: null, text: null,        // texto da mensagem
        scroll: true,                   // scroll para o conteudo
        url: null,                      // req. ajax para renderização no corpo do modal
        dialog: false,                  // define se é um popup ou não
        confirm: false,                 // define se é uma tela deconfirmação
        close: true,                    // define se mostra ou não o botao de fechar
        closebutton: false,              // define se o botao de fechar deve aparecer na barra de botoes no rodapé
        cancelbutton: false,            // define se o botao de cancelar deve aparecer na barra de botoes no rodapé
        okbutton: false,                // define se o botao de OK deve aparecer na barra de botoes no rodapé
        divPai: null, target: null,     // define qual o target pai para o mensagem        
        height: "auto",                 // seta o height da tela de mensagem
        maxheight: 300,
        width: null,                     // seta o width da tela de mensagem
        maxwidth: 500,
        timeOut: null,                 // seta um timeout para exibição da mensagem
        OkEvent: null,                  // customiza o evento onclick do botao de ok
        CancelEvent: null,              // customiza o evento onclick do botao de cancelar
        CloseEvent: null,               // customiza o evento onclick do botao de fechar
        tabindex: -1,
        metodoInsercaoDivPai: "prepend",// determina a posição se será acima ou abaixo
        // botoes customizados
        // ex: buttons: {
        //      ok: { name: "OK", id:"btOk", type:"button", class:"btn", click: function(){} },
        //      cancelar: { onclick: function(){} } 
        // }
        buttons: {}
    };
    if (!defaults.closebutton && !defaults.cancelbutton && !defaults.okbutton) {
        defaults.okbutton = true;
    }

    var options = $.extend({}, defaults, Options);

    // seta o id da mensagem
    var id = "ModalPopUp" + data.getDate() + data.getTime();
    $(nMensagem).attr("id", id);

    // seta o id do container
    var containerId = "c" + id;
    $(nMensagemContainer).attr("id", containerId);
    $(nMensagemContainer).attr("class", "ModalPopUpMensagem");

    // verifica se existe eventos para botões ok ou cancelar
    // se existir cria os bottoes
    if (options.OkEvent || options.okbutton || options.confirm) {
        options.buttons.ok = {
            name: "OK",
            "class": "btn btn-primary",
            click: function () {
                $("#" + id).modal("hide");
                setTimeout(function () { $("#" + containerId).remove(); }, 2000);
                if (options.OkEvent) options.OkEvent();
            }
        };
    }
    if (options.CancelEvent || options.cancelbutton || options.confirm) {
        options.buttons.cancel = {
            name: "Cancelar",
            "class": "btn",
            click: function () {
                $("#" + id).modal("hide");
                setTimeout(function () { $("#" + containerId).remove(); }, 2000);
                if (options.CancelEvent) options.CancelEvent();
            }
        };
    }
    if (options.dialog && !options.confirm && (options.CloseEvent || options.closebutton)) {
        options.buttons.close = {
            name: "Fechar",
            "class": "btn",
            click: function () {
                $("#" + id).modal("hide");
                setTimeout(function () { $("#" + containerId).remove(); }, 2000);
                if (options.CloseEvent) options.CloseEvent();
            }
        };
        $(options.buttons.close).attr("aria-hidden", "true").attr("data-dismiss", "modal");
    }

    // inclução do botão fechar
    if (options.close) {
        // inclui o botão de fechar - cabeçalho
        btClose = document.createElement("button");
        $(btClose).attr("type", "button")
            .addClass("close")
            .click(function () {
                $("#" + id).modal("hide");
                setTimeout(function () { $("#" + containerId).remove(); }, 2000);
                if (options.CloseEvent) options.CloseEvent();
            })
            .html("&times;");
    }

    // verifica o tipo de mensagem
    if (options.tipo || options.type) {
        var type = options.tipo || options.type;
        var intRegex = /^\d+$/;
        if (!intRegex.test(type)) type = type.toLowerCase();
        switch (type) {
            case "alerta": case "alert": case 1:
                mClass = "alert-block";
                mTituloClass = "text-warning";
                if (options.defaulttitle && !(options.titulo || options.title))
                    options.title = defaultTitle[0];
                break;
            case "aviso": case "info": case 2:
                mClass = "alert-info";
                mTituloClass = "text-info";
                if (options.defaulttitle && !(options.titulo || options.title))
                    options.title = defaultTitle[1];
                break;
            case "erro": case "error": case 3:
                mClass = "alert-danger";
                mTituloClass = "text-danger";
                if (options.defaulttitle && !(options.titulo || options.title))
                    options.title = defaultTitle[2];
                break;
            case "sucesso": case "success": case 4:
                mClass = "alert-success";
                mTituloClass = "text-success";
                if (options.defaulttitle && !(options.titulo || options.title))
                    options.title = defaultTitle[3];
                break;
            default:
                mClass = null;
                mTituloClass = null;
                if (options.defaulttitle && !(options.titulo || options.title))
                    options.title = defaultTitle[4];
                break;
        }
    }

    // verifica se existe botões extras           
    if (typeof options.buttons === "object") {
        var hasButtons = false;
        for (var chave in options.buttons) {
            hasButtons = true;
            break;
        }
        // se existir botões extras
        if (hasButtons) {
            $.each(options.buttons, function (name, props) {
                props = $.isFunction(props) ? { click: props, text: name } : props;
                var btName = (props.name) ? props.name : name;
                var type = (props.type) ? props.type : "button";
                var button = $('<button type="' + type + '">' + btName + "</button>")
                    .click(props.click || props.onclick);

                $.each(props, function (key, value) {
                    if (key === "click" || key === "type") {
                        return;
                    }
                    if (key in button) {
                        button[key](value);
                    } else {
                        button.attr(key, value);
                    }
                });
                $(modalFooter).append(button);
            });
        }
    }


    // configura o tipo de mensagem
    if (options.dialog) {
        $(nMensagem).attr("aria-labelledby", "ModalLabel")
            .attr("role", "dialog")
            .attr("tabindex", options.tabindex)
            .addClass("modal fade");

        if (options.width) {
            $(nMensagem).width(options.width);

            // verificando o tipo de tamanho
            if (typeof (options.width) == "string") {
                if (options.width.substring(options.width.length - 1) == "%") {
                    var tipo = options.width.split("%");
                    $(nMensagem).css("margin", "auto auto auto auto");
                    $(nMensagem).css("left", ((100 - tipo[0]) / 2) + "%");
                }
            }
        }

        $(modalDialog).attr("role", "document").addClass("modal-dialog");
        $(modalContent).addClass("modal-content");
        $(modalHeader).addClass("modal-header");
        $(modalBody).addClass("modal-body");
        $(modalFooter).addClass("modal-footer");

        // inclução do botão fechar
        if (options.close) {
            // inclui o botão de fechar - cabeçalho               
            $(btClose).attr("aria-hidden", "true").attr("data-dismiss", "modal");
            $(modalHeader).append(btClose);
        }
        // seta o titulo para a caixa de dialogo
        if (defaultTitle === true || options.titulo || options.title) {
            modalLabel = document.createElement("h4");
            $(modalLabel).attr("id", "ModalLabel");
            if (options.titulo || options.title) {
                title = options.titulo || options.title;
                $(modalLabel).attr("title", title).addClass(mTituloClass).html(title);
            } else {
                $(modalLabel).html("&nbsp;");
            }
            $(modalHeader).append(modalLabel);
        }

        // seta o texto da mensagem
        if (options.texto || options.text) {
            $(modalBody).height(options.height).addClass("alert").addClass(mClass);
            $(modalBody).css({ "max-height": options.maxheight + "px" });
            if (options.scroll)
                $(modalBody).addClass("scroll");
            $(modalBody).append($("<p>").html(options.texto || options.text));
        }
        if (options.url) {
            var destino = "#" + id + " div[class='modal-body']";
            rAjax({
                destino: (options.destino) ? options.destino : destino,
                url: options.url,
                loading: (options.loading) ? options.loading : destino
            });
        }
        $(modalContent).append(modalHeader);
        $(modalContent).append(modalBody);
        $(modalContent).append(modalFooter);
        $(modalDialog).append(modalContent);
        $(nMensagem).append(modalDialog);
        $(nMensagem).modal("show");
    }
    // caso nao seja um alert normal
    else {
        $(nMensagem).addClass("alert " + mClass + " alert-dismissible");
        $(btClose).attr("role", "alert");
        // inclução do botão fechar
        if (options.close) {
            // inclui o botão de fechar - cabeçalho       
            $(btClose).attr("data-dismiss", "alert");
            $(nMensagem).append(btClose);
        }
        // seta o titulo para a caixa de dialogo

        if (defaultTitle === true || options.titulo || options.title) {
            modalLabel = document.createElement("h4");
            $(modalLabel).attr("id", "ModalLabel");
            if (options.titulo || options.title) {
                title = (options.titulo || options.title);
                $(modalLabel).attr("title", title)
                    .addClass(mTituloClass)
                    .html(title);
            } else {
                $(modalLabel).html("&nbsp;");
            }
            $(nMensagem).append(modalLabel);
        }
        // seta o texto da mensagem
        if (options.texto || options.texto) {
            $(nMensagem).append("<p>" + (options.texto || options.text) + "</p>");
            if (options.scroll)
                $(nMensagem).addClass("scroll");
        }
        $(".row-fluid.body-content").append(modalFooter);
    }

    $(nMensagemContainer).prepend(nMensagem);

    // verifica se tem um div pai
    if (Options.divPai) {
        Options.divPai = (Options.divPai.indexOf("#") == -1 && Options.divPai.indexOf(".") == -1) ? "#" + Options.divPai : Options.divPai;
        if (options.metodoInsercaoDivPai === "prepend")
            $(Options.divPai).prepend(nMensagemContainer);
        else
            $(Options.divPai).append(nMensagemContainer);
    }
    else {
        if (options.metodoInsercaoDivPai === "prepend")
            $(".row-fluid.body-content").prepend(nMensagemContainer);
        else
            $(".row-fluid.body-content").append(nMensagemContainer);
    }

    // se tiver um timeOut
    if (options.timeOut) {
        setTimeout(function () {
            $("#" + containerId).animate({ height: "toggle" }, "slow");
            $("#" + id).modal("hide");
            setTimeout(function () { $("#" + containerId).remove(); }, 1500);
        }
            , Options.timeOut);
    }
    if (!Options.divPai)
        $(this).scrollTop(0);
    else
        $(Options.divPai).scrollTop(0);

    return $(nMensagemContainer);
}
function verificaValor(valor) {
    return valor !== "" && valor !== null && valor !== undefined;
}
function aplicarCSSModal() {
    $("a[data-ajax-confirm]").click(function (ev) {
        var href = $(this).attr("href");
        var dataAjax = $(this).attr("data-ajax");
        var dataAjaxBegin = $(this).attr("data-ajax-begin");
        var dataAjaxComplete = $(this).attr("data-ajax-complete");
        var dataAjaxMethod = $(this).attr("data-ajax-method");
        var dataAjaxLoading = $(this).attr("data-ajax-loading");
        var dataAjaxMode = $(this).attr("data-ajax-mode");
        var dataAjaxUpdate = $(this).attr("data-ajax-update");
        var dataAjaxFailure = $(this).attr("data-ajax-failure");

        if (!$("#dataConfirmModal").length) {
            $("body").append('<div style="top:10%;" id="dataConfirmModal" class="bootbox modal fade bootbox-confirm in" role="dialog" aria-labelledby="dataConfirmLabel" aria-hidden="false"><div class="modal-dialog"><div class="modal-content"><div class="modal-body"><div class="bootbox-body"></div><div class="modal-footer"><a class="btn btn-primary" id="dataConfirmOK" data-dismiss="modal" aria-hidden="true">OK</a><button data-dismiss="modal" aria-hidden="true" type="button" class="btn btn-default">Cancelar</button></div></div></div></div>');
        }
        $("#dataConfirmModal").find(".bootbox-body").text($(this).attr("data-ajax-confirm"));
        $("#dataConfirmOK").attr("href", href).
            attr("data-ajax", dataAjax).
            attr("data-ajax-begin", dataAjaxBegin).
            attr("data-ajax-complete", dataAjaxComplete).
            attr("data-ajax-method", dataAjaxMethod).
            attr("data-ajax-loading", dataAjaxLoading).
            attr("data-ajax-mode", dataAjaxMode).
            attr("data-ajax-update", dataAjaxUpdate).
            attr("data-ajax-failure", dataAjaxFailure);

        $("#dataConfirmModal").modal({ show: true });
        return false;
    });

}
function FormatarCpfCnpj(valor) {
    if (valor == null || valor == "") return valor;

    valor = valor.replace(".", "").replace(".", "").replace("-", "").replace("/", "");

    if (verificaValor(valor)) {
        if (valor.length == 14)
            return FormatarCnpj(valor);
        else if (valor.length == 11)
            return FormatarCpf(valor);
        else
            return valor;
    }
    else
        //Caso nao caia em nenhum dos if
        return valor;
}
function FormatarCnpj(valor) {
    return valor.substring(0, 2) + "." + valor.substring(2, 5) + "." + valor.substring(5, 8) + "/" + valor.substring(8, 12) + "-" + valor.substring(12);
}
function FormatarCpf(valor) {
    return valor.substring(0, 3) + "." + valor.substring(3, 6) + "." + valor.substring(6, 9) + "-" + valor.substring(9);
}
function FormatarNomeEnum(valor) {
    if (valor == null || valor == "") return valor;

    valor = valor.replaceAll("_____)", ")");
    valor = valor.replaceAll("_____", "(");
    valor = valor.replaceAll("____", "´");
    valor = valor.replaceAll("___", "-");
    valor = valor.replaceAll("__", "/");
    valor = valor.replaceAll("_", " ")

    return valor;
}
function ReplaceAll(str, needle, replacement) {
    return str.split(needle).join(replacement);
}
function RemoverMascara(valor) {
    if (!verificaValor(valor)) return valor;

    valor = ReplaceAll(valor, "_", "");
    valor = ReplaceAll(valor, "-", "");
    valor = ReplaceAll(valor, "/", "");
    valor = ReplaceAll(valor, ".", "");
    return valor;
}
function EhMatriz(cnpj) {
    cnpj = RemoverMascara(cnpj);

    if (cnpj.length !== 14) return false;

    if (cnpj.substring(8, 12) === "0001")
        return true;
    else
        return false;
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
            $('<div id="' + divId + '" class="input-group"><label for="' + campoData[0].id + '" class="input-group-addon btn"><span class="glyphicon glyphicon-calendar"></span></label></div>').insertBefore(campoData).closest(".controls");
            campoData.prependTo($(idDiv));
        }

        campoData.parent().find(".input-group-addon, .glyphicon-calendar").click(function () {
            campoData.focus();
        });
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
            if (!verificaValor(campoData[0].value.replace(/\D/g, ""))) {
                campoData.unmask(mascara);
                campoData.mask(mascara);
            } else
                valmsg.remove();
        }).on("changeDate", function (ev) {
            if (!verificaValor(campoData[0].value.replace(/\D/g, ""))) {
                campoData.unmask(mascara);
                campoData.mask(mascara);
            } else
                valmsg.remove();
        }).on("clearDate", function (ev) {
            if (!verificaValor(campoData[0].value.replace(/\D/g, ""))) {
                campoData.unmask(mascara);
                campoData.mask(mascara);
            } else
                valmsg.remove();
        });

        campoData.on("focus", function (ev) {
            campoData.unmask(mascara);
            campoData.mask(mascara);
        });

        campoData.removeAttr("data-val-date");
        if (verificaValor(campoData[0].value.replace(/\D/g, ""))) {
            campoData.unmask(mascara);
            campoData.mask(mascara);
            campoData.datepicker("setDate", campoData[0].value);
        }
    } catch (e) { }
}
function obterExtensoesAnexo() {
    return ["jpg", "jpeg", "png", "pdf", "p7s"];
}
function getFormData($form) {
    var unindexed_array = $form.serializeArray();
    var indexed_array = {};

    $.map(unindexed_array, function (n, i) {
        indexed_array[n["name"]] = n["value"];
    });

    return indexed_array;
}
function habilitarbtnpesquisa(acordion) {
    if ($(acordion).hasClass("habilitarbotaofiltro")) {
        var form = $(acordion).find("form:first").attr("id");
        $(acordion).find(".panel-title").prepend('<div style="float: right; margin-top: -0.5%; margin-right: -1%;"> <button class="btn btn-primary btn-sm btnfiltropaneltitle" type="button" onclick="$(\'#' + form + '\').submit();">Filtrar</button></div>');
    }
}
function inicializarComponentes() {
    $('[data-toggle="tooltip"], .btnTooltip').tooltip();
    $('[data-toggle="popover"]').popover();
    aplicarCSSModal();
}
function gerarNovaCaptcha($img, $campoCaptcha) {
    var src = contentRoot + "Shared/ObterCaptcha";
    d = new Date();
    $img.attr("src", src + "?" + d.getTime());
    $campoCaptcha.val("");
}
function ehData(txtDate) {
    var currVal = txtDate;
    if (!verificaValor(currVal)) return false;
    //Declare Regex 

    var rxDatePattern = /^(\d{1,2})(\/|-)(\d{1,2})(\/|-)(\d{4})$/;
    var dtArray = currVal.match(rxDatePattern); // is format OK?

    if (dtArray === null) return false;
    //Checks for dd/mm/yyyy format.

    dtDay = parseInt(dtArray[1]);
    dtMonth = parseInt(dtArray[3]);
    dtYear = parseInt(dtArray[5]);

    if (dtMonth < 1 || dtMonth > 12) return false;

    else if (dtDay < 1 || dtDay > 31) return false;

    else if ((dtMonth === 4 || dtMonth === 6 || dtMonth === 9 || dtMonth === 11) && dtDay === 31) return false;

    else if (dtMonth === 2) {
        var isleap = (dtYear % 4 === 0 && (dtYear % 100 !== 0 || dtYear % 400 === 0));

        if (dtDay > 29 || (dtDay === 29 && !isleap)) return false;
    }

    return true;
}
function aplicarConfiguracaoCss() {
    aplicarCSSModal();
    $("[data-toggle='tooltip']").tooltip();
    $("[data-toggle='popover']").popover();
    $(".btnTooltip").tooltip();
    $(".collapse").collapse("hide");
}
function limparAlertDismissible() {
    if ($(".alert-dismissible").length !== 0)
        $(".alert-dismissible").find("button").click();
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
function uploadAutomaticoFileInput(input) {
    var btnUpload = $(input).parent().parent().find(".fileinput-upload.fileinput-upload-button");
    if (btnUpload.length > 0) {
        setTimeout(function () {
            btnUpload.click();
        }, 500);
    }
}
function copiarParaAreTransferencia(valor, divMensagem) {
    if (!verificaValor(valor)) return;

    var textarea = document.createElement('textarea');
    textarea.textContent = valor;
    document.body.appendChild(textarea);

    var selection = document.getSelection();
    var range = document.createRange();

    range.selectNode(textarea);
    selection.removeAllRanges();
    selection.addRange(range);

    if (document.execCommand('copy') && verificaValor(divMensagem))
        Mensagem({ texto: valor + ' copiado com sucesso!', tipo: 'sucesso', defaulttitle: false, divPai: divMensagem, metodoInsercaoDivPai: 'apend' });

    selection.removeAllRanges();
    document.body.removeChild(textarea);
}