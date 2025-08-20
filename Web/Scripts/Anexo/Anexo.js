$(".btnanexo").tooltip();
$(".componenteAnexo").treed({ openedClass: "glyphicon-folder-open", closedClass: "glyphicon-folder-close" });
$(document).on("click", ".btnanexoview", function () {
    carregarAnexo(this, $(this).data("identificador"));
});
$(document).on("click", ".btnanexoanterior", function () {
    var identificador = $(this).parent().attr("id").replace("nav-buttons-anexo-", "");
    var li = $("#componenteAnexo-" + identificador).find("li.podeservisalizado");
    var selecionado = $(li).find("a.btnanexoview[data-selecionado=true]").parent();
    var anterior;

    if (selecionado.length <= 0)
        anterior = $(li.get(0));
    else {
        anterior = $(li[li.index(selecionado) - 1]);

        if (anterior.length <= 0)
            anterior = selecionado;
    }

    carregarAnexo(anterior.find("a"), identificador);
});
$(document).on("click", ".btnanexoproximo", function () {
    var identificador = $(this).parent().attr("id").replace("nav-buttons-anexo-", "");
    var li = $("#componenteAnexo-" + identificador).find("li.podeservisalizado");
    var selecionado = $(li).find("a.btnanexoview[data-selecionado=true]").parent();
    var proximo;

    if (selecionado.length <= 0)
        proximo = $(li.get(0));
    else {
        proximo = $(li[li.index(selecionado) + 1]);

        if (proximo.length <= 0)
            proximo = selecionado;
    }

    carregarAnexo(proximo.find("a"), identificador);
});
$(document).on("click", ".btnvisualizaranexo", function () {
    var identificador = $(this).parent().attr("id").replace("nav-buttons-anexo-", "");
    var li = $("#componenteAnexo-" + identificador).find("li.podeservisalizado");
    var selecionado = $(li).find("a.btnanexoview[data-selecionado=true]").parent();

    if (selecionado.length <= 0)
        selecionado = $(li.get(0));
    else
        selecionado = $(li[li.index(selecionado)]);

    var a = selecionado.find("a");
    var arquivoID = $(a).data("arquivoid");

    if (verificaValor(arquivoID)) {

        if ($("#documento-modal").length > 0)
            $("#documento-modal").remove();

        var div = $("#divImagem" + identificador);

        if (div.length === 0) {
            var novadiv = document.createElement("div");
            novadiv.id = "divImagem" + identificador;
            $("body").append(novadiv);
            div = $("#divImagem" + identificador);
        }

        div.load(contentRoot + "Anexo/ImagemOuPdfPorArquivoID", { arquivoID: arquivoID }, function () { });
    }
});

function carregarAnexo(anexo, identificador) {
    $($(anexo).parents("div:first")).find(".btnanexoview").attr("data-selecionado", false);
    $($(anexo).parents("div:first")).find(".btnanexoview").removeClass("active");
    $(anexo).parents(".gr-section.gr-help:first").attr("id", "grsectiongrhelp-" + identificador);

    $(anexo).attr("data-selecionado", true);
    $(anexo).addClass("active");
    var titulo = verificaValor($(anexo).attr("data-original-title")) ? $(anexo).attr("data-original-title") : "";
    $(".breadcrumb-" + identificador).find("a").empty();
    $(".breadcrumb-" + identificador).find("a").append(titulo);
    $(".breadcrumb-" + identificador).find("a").attr("data-original-title", titulo);
    $(".breadcrumb-" + identificador).find("a").attr("title", titulo);

    $("#btnanexoexcluir-" + identificador).attr("href", $(anexo).attr("data-urlRemoverAnexo"));
    $("#btnanexoexcluir-" + identificador).attr("data-ajax-confirm", "Deseja realmente excluir o anexo " + titulo + "?");

    $("#viwer-anexo-" + identificador).empty();

    if (verificaValor($(anexo).attr("data-observacao")))
        $("#viwer-anexo-" + identificador).append("<h3 id='observacao-" + identificador + "'><b>Observação: </b>" + $(anexo).attr("data-observacao") + "</h3>");

    if (verificaValor($(anexo).attr("data-descricaoanexoprocesso")))
        $("#viwer-anexo-" + identificador).append("<h3 id='descricaoa-" + identificador + "'><b>Descrição: </b>" + $(anexo).attr("data-descricaoanexoprocesso") + "</h3>");

    if (JSON.parse($(anexo).attr("data-ehimagem"))) {
        $("#btnprintanexo-" + identificador).show("slow");
        $("#btnrotateanexo-" + identificador).show("slow");
        $("#viwer-anexo-" + identificador).append('<div style="width: 100%; overflow: auto" align="center"><img data-rotatevalue="0" id="imganexo-' + identificador + '" class="img-responsive" src="' + $(anexo).attr("data-src") + '" width="100%" height="500" align="center" hspace="5" vspace="5"></div>');
    } else {
        $("#btnprintanexo-" + identificador).hide("slow");
        $("#btnrotateanexo-" + identificador).hide("slow");
        $("#viwer-anexo-" + identificador).append('<embed id="embedanexo-' + identificador + '" src="' + $(anexo).attr("data-src") + '" style="width: 100%;" height="500" type="' + $(anexo).attr("data-type") + '">');
    }

    $(".btnanexo").tooltip();
}
function printImage(identificador) {
    var width = $(window).width() * 0.9;
    var height = $(window).height() * 0.9;
    var content = '<!DOCTYPE html>' +
        '<html>' +
        '<head><title></title></head>' +
        '<body onload="window.focus(); window.print(); window.close();">' +
        '<img src="' + $("#imganexo-" + identificador).attr("src") + '" style="width: 100%;" />' +
        '</body>' +
        '</html>';
    var options = "toolbar=no,location=no,directories=no,menubar=no,scrollbars=yes,width=" + width + ",height=" + height;
    var printWindow = window.open('', 'print', options);
    printWindow.document.open();
    printWindow.document.write(content);
    printWindow.document.close();
    printWindow.focus();
}
function rotateImage(identificador) {
    var valueRotate = $("#imganexo-" + identificador).data("rotatevalue");
    valueRotate += 90;
    $("#imganexo-" + identificador).rotate(valueRotate);
    $("#imganexo-" + identificador).data("rotatevalue", valueRotate);
}
function atualizarCssModalAnexoEAplicarComponente(identificador) {
    aplicarCSSModal();
    $("componenteAnexo-" + identificador).treed({ openedClass: "glyphicon-folder-open", closedClass: "glyphicon-folder-close" });
}