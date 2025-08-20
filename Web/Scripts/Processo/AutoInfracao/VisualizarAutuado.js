(function ($, window, document) {
    CKEDITOR.config.readOnly = true;
    $(".btnTooltip").tooltip();
    $("#dvDadosProcesso").find(".collapse").collapse("hide");
    if ($(".JustificativaRecursoTextArea").length > 0) {
        $(".JustificativaRecursoTextArea").ckeditor({
            removeButtons: "Underline,JustifyCenter,Bold,Italic,Underline,Strike,Subscript,Superscript,RemoveFormat,Cut,Copy,Paste,PasteText,PasteFromWord,Undo,Redo,About,Link,Unlink,Anchor,Styles,Format,Font,FontSize,SpecialChar,TableTools,Tab,Table,Image,NumberedList,BulletedList,Outdent,Indent,Blockquote,CreateDiv,JustifyLeft,JustifyRight,JustifyBlock,BidiLtr,BidiRtl,InsertPre,a11yhelp,Scayt,wsc,HorizontalRule,spellchecker"
        });
    }

    $(document).on("click", ".btnVisualizarJulgamento", function () {
        $("#tabProcessoAutoInfracao a[href='#julgamentos']").tab("show");
        $("#collapseJulgamento" + $(this).data("processoaijulgamentoid")).collapse("show");
    });
    $(document).on("click", ".btnVisualizarConfissaoDivida", function () {
        $("#tabProcessoAutoInfracao a[href='#confissaodivida']").tab("show");
    });
    $("#tabProcessoAutoInfracao a").click(function () {
        $("#dvDadosProcesso").find(".collapse").collapse("hide");
    });
    $(document).on("click", ".visualizarRelato, .visualizarOficio", function () {
        $("#tituloDocumento").empty().append($(this).data("titulo"));
        $("#textoDocumento").empty().append($(this).data("texto"));

        $("#modal-visualizar-documento").modal("show");
    });
    $(document).on("click", ".btnGerarSegundaViaBoletoParcelaConfissaoDivida", function () {
        if ($(this).hasClass("disabled")) return;

        var processoautoinfracaoid = $(this).data("processoautoinfracaoid");
        var numero = $(this).data("numero");
        var nossonumero = $(this).data("nossonumero");

        bootbox.confirm("Deseja gerar 2ª via do boleto da parcela " + numero + " com o nosso número " + nossonumero + "?", function (result) {
            if (result) {
                $("#dvDadosProcesso").load(contentRoot + "ProcessoAutoInfracao/GerarSegundaViaBoletoParcelaConfissaoDividaAutuado", { processoAutoInfracaoID: processoautoinfracaoid, numero: numero, nossoNumero: nossonumero }, function () {
                    aplicarConfiguracaoCss();
                });
            }
        });
    });
}(window.jQuery, window, document));

function finalizarFechandoModal(idmodal) {
    $("#" + idmodal).modal("hide");
    aplicarConfiguracaoCss();
}