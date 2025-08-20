(function ($, window, document) {
    $("nav, footer, #divContakoWidgetJSIntegrado").remove();
    $(document).on("shown.bs.collapse", ".divProcessosItemOuSubitem", function () {
        var divPanelBody = $(this).children();
        if (verificaValor(divPanelBody.text().trim())) return;

        $.get(window.contentRoot + "Reuniao/ObterProcessosParaVisualizacaoPorItemPaiID", { id: $("#Codigo").val(), reuniaoItemPaiID: divPanelBody.data("reuniaoitempaiid"), ultimaOrdem: 0, exibirAcoes: false }).success(function (data) {
            var ul = "<div><ul class='itemvotacao-ul' id='ulSubitem" + divPanelBody.data("reuniaoitempaiid") + "'>";
            ul += data;
            ul += "</ul></div>";

            divPanelBody.html(ul);
            inicializarComponentes();
        });
    });
    $(".divProcessosItemOuSubitem > div").on("scroll", function () {
        if ($(this).scrollTop() + $(this).innerHeight() >= $(this)[0].scrollHeight && Boolean($("#CarregouTodosOsProcessoDoItem" + $(this).data("reuniaoitempaiid")).val()) !== true) {
            var ul = $("#ulSubitem" + $(this).data("reuniaoitempaiid"));

            $.get(window.contentRoot + "Reuniao/ObterProcessosParaVisualizacaoPorItemPaiID", { id: $("#Codigo").val(), reuniaoItemPaiID: $(this).data("reuniaoitempaiid"), ultimaOrdem: $(this).find("li:last").data("ordem"), exibirAcoes : false }).success(function (data) {
                ul.append(data);
                inicializarComponentes();
            });
        }
    });
    $(document).on("click", "i[data-toggle='collapse']", function () {
        if (!$(this).hasClass("glyphicon-chevron-right")) return;

        if (!$(this).hasClass("collapsed"))
            $(this).addClass("rotacionar-90");
        else
            $(this).removeClass("rotacionar-90");
    });

    $(document).on("click", ".btnResumo", function () {
        if ($(this).hasClass("disabled")) return;
        $("#spResumo").html($(this).data("resumo"));

        $("#modal-resumo").modal("show");
    });

}(window.jQuery, window, document));

