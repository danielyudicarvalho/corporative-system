var page = 1,
    inCallback = false,
    hasReachedEndOfInfiniteScroll = false;

$('#dvMenuDoc').on('scroll', function() {
        if (hasReachedEndOfInfiniteScroll === false && $(this).scrollTop() + $(this).innerHeight() >= $(this)[0].scrollHeight) {
            loadMoreToInfiniteScrollUl();
        }
    });

function loadMoreToInfiniteScrollUl() {
    if (page > -1 && !inCallback) {
        inCallback = true;
        page++;
        $.ajax({
            type: 'GET',
            url: contentRoot + "ProcessoAdministrativo/MenuDocumentosVisualizar",
            data: { id: $("#IdGuid").val(), pagina: page },
            success: function (data, textstatus) {
                if (data != '') {
                    $("ul.infinite-scroll").append(data);

                    if (!$("ul.infinite-scroll li").last().find('a').length)
                        page = -1;
                }
                else {
                    page = -1;
                }

                inCallback = false;
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
            }
        });
    }
}

$(document).on('shown.bs.tab', function (e) {

    if (e.target.hash !== '#dvDocumentos') return;

    if ($("ul.infinite-scroll").length > 0 && $("ul.infinite-scroll li").length <= 0) {

        $.ajax({
            type: 'GET',
            url: contentRoot + "ProcessoAdministrativo/MenuDocumentosVisualizar",
            data: { id: $("#IdGuid").val() },
            success: function(data, textstatus) {
                if (data != '') {
                    $("ul.infinite-scroll").append(data);
                    page = 1;
                }
            }
        });
    }

    if ($("div.panel-collapse.in ul").length > 0 && $("div.panel-collapse.in ul li").length <= 0) {

        $.ajax({
            type: 'GET',
            url: contentRoot + "ProcessoAdministrativo/MenuDocumentosVolumeVisualizar",
            data: { id: $("#IdGuid").val() },
            success: function (data, textstatus) {
                if (data != '') {
                    $("div.panel-collapse.in ul").append(data);
                }
            }
        });
    }

});

$(document).on("click", ".menuVolume", function () {

    var id = $(this).data("id");
    var div = this.attributes.href.value;

    if ($(div + " ul").length > 0 && $(div +" ul li").length <= 0) {

        $.ajax({
            type: 'GET',
            url: contentRoot + "ProcessoAdministrativo/MenuDocumentosVolumeVisualizar",
            data: { id: $("#IdGuid").val(),volume :id },
            success: function (data, textstatus) {
                if (data != '') {
                    $(div + " ul").append(data);
                }
            }
        });
    }

});

$(document).on("click", "#btnCarregarMaisDocumentos", function () {

    if ($("ul.infinite-scroll li").length < 0)
        return;

    var pgAtual = $('ul.infinite-scroll li:last-child').find('a').data('page');

    if (!verificaValor(pgAtual))
        return;

    pgAtual++;

    $.ajax({
        type: 'GET',
        url: contentRoot + "ProcessoAdministrativo/MenuDocumentosVisualizar",
        data: { id: $("#IdGuid").val(), pagina: pgAtual },
        success: function (data, textstatus) {
            if (data != '') {
                $("ul.infinite-scroll").append(data);
            }
        }
    });

});



$(document).on("click", ".docProcesso", function () {
    var id = $(this).data("id");

    var codigo = $(this).data("codigo");

    if (!verificaValor(id) || !verificaValor(codigo))
        return;
    if ($("#tab" + id).length) {
        if ($("#pdf" + id).length)
            $("#pdf" + id).attr('src',$("#pdf" + id).attr('src'));
        return;
    }
    $.ajax({
        type: 'GET',
        url: contentRoot + "ProcessoAdministrativo/CarregarDocumentoVisualizacao",
        data: { id: id, codigo : codigo },
        success: function (data, textstatus) {
            if (data != '') {

                $.each($('#dvCarregamentoDocumento div'), function (index, element) {
                    $(element).removeClass("active");
                });

                $("#dvCarregamentoDocumento").append(data);
                aplicarCSSModal();
                $("[data-toggle='tooltip']").tooltip();
                $("[data-toggle='popover']").popover();
                $(".btnTooltip").tooltip();
            }
        }
    });
});

function showNoMoreRecords() {
    hasReachedEndOfInfiniteScroll = true;
}