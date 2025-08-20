(function ($, window, document) {
    $(function () {
        CKEDITOR.config.height = "10em";
    });   

    $(document).on("click", ".btnItemPauta", function () {
        if ($(this).hasClass("disabled")) return;

        $("#TipoProcessoValorID", "#frmItemPauta").select2("val", "");
        $("#ProcessoAdministrativoID", "#frmItemPauta").select2("val", "");
        $("#ProcessoAdmDocumentoID", "#frmItemPauta").select2("val", "");
        $("#ProcessoAtendimentoID", "#frmItemPauta").select2("val", "");
        $("#AcaoValorID", "#frmItemPauta").select2("val", "");
        $("#Resumo", "#frmItemPauta").val("");
        $("#Resumo", "#frmItemPauta").ckeditor();
        $("#ReuniaoPautaID", "#frmItemPauta").val($(this).data("id"));
        $("#ReuniaoPautaItemPaiID", "#frmItemPauta").val($(this).data("pai-id"));

        limparAlertDismissible();

        $("#item-pauta-modal").modal("show");
    });
    $(document).on("click", ".btnEditarItemPauta", function () {
        if ($(this).hasClass("disabled")) return;

        $("#ReuniaoPautaID", "#frmEditarItemPauta").val($(this).data("id"));
        $("#ReuniaoPautaItemID", "#frmEditarItemPauta").val($(this).data("item-id"));

        $("#divEditarItemModalBody").empty().load(window.contentRoot + "ReuniaoPauta/CarregarViewModelEditarItemModal", { id: $(this).data("id"), reuniaoPautaItemID: $(this).data("item-id") }, function () {
            if ($("#Resumo", "#frmEditarItemPauta").length > 0) {
                $("#Resumo", "#frmEditarItemPauta").ckeditor();
                $("#divEditarItemModalBody").find("select").select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true });

                if (verificaValor($("#ProcessoAdministrativoID", "#frmEditarItemPauta").select2("val")))
                    habilitarDropProcessoAdmDocumentoOuProcessoAdministrativo("1008", "#frmEditarItemPauta");

                if (verificaValor($("#ProcessoAdmDocumentoID", "#frmEditarItemPauta").select2("val")))
                    habilitarDropProcessoAdmDocumentoOuProcessoAdministrativo("1012", "#frmEditarItemPauta");

                if (verificaValor($("#ProcessoAtendimentoID", "#frmEditarItemPauta").select2("val")))
                    habilitarDropProcessoAdmDocumentoOuProcessoAdministrativo("1043", "#frmEditarItemPauta");

                rebindForm("#frmEditarItemPauta");
            }

            limparAlertDismissible();
            $("#editar-item-pauta-modal").modal("show");
        });
    });
    $(document).on("shown.bs.collapse", ".divProcessosItemOuSubitem", function () {
        var divPanelBody = $(this).children();
        if (verificaValor(divPanelBody.text().trim())) return;

        $.get(window.contentRoot + "ReuniaoPauta/ObterProcessosParaVisualizacaoPorPautaItemPaiID", { reuniaoPautaID: $("#ReuniaoPautaID").val(), reuniaoPautaItemPaiID: divPanelBody.data("reuniaopautaitempaiid"), ultimaOrdem: 0 }).success(function (data) {
            var tabela = "<table class='table table-bordered table-condensed table-hover table-responsive table-striped' id='tabelaSubItem" + divPanelBody.data("reuniaopautaitempaiid") + "'><thead><tr><th>Ordem</th><th>Processo</th><th>Resumo</th><th></th></tr></thead><tbody>";
            tabela += data;
            tabela += "</tbody></table>";

            divPanelBody.html(tabela);

            inicializarComponentes();
        });
    });
    $(".divProcessosItemOuSubitem > .panel-body").on("scroll", function () {
        if ($(this).scrollTop() + $(this).innerHeight() >= $(this)[0].scrollHeight && Boolean($("#CarregouTodosOsProcessoDoItem" + $(this).data("reuniaopautaitempaiid")).val()) !== true) {
            var tabela = $("#tabelaSubItem" + $(this).data("reuniaopautaitempaiid") + ">tbody");

            $.get(window.contentRoot + "ReuniaoPauta/ObterProcessosParaVisualizacaoPorPautaItemPaiID", { reuniaoPautaID: $("#ReuniaoPautaID").val(), reuniaoPautaItemPaiID: $(this).data("reuniaopautaitempaiid"), ultimaOrdem: $(this).find("tr:last").data("ordem") }).success(function (data) {
                tabela.append(data);
                inicializarComponentes();
            });
        }
    });
    $(document).on("click", ".visualizarTextoConvocacao", function (e) {
        $("#divTextoConvocacao").html($(this).data("texto"));
        $("#modalVisualizarTextoConvocacao").modal("show");
    });
    $(document).on("shown.bs.modal", "#modalAdicionarConvocado", function () {
        $("#PessoaID", "#formModalAdicionarConvocado").val("");
        $("#Nome", "#formModalAdicionarConvocado").val("");
        $("#Email", "#formModalAdicionarConvocado").val("");
        $("#Descricao", "#formModalAdicionarConvocado").val("");
    });
    $(document).on("click", ".btnCancelarConvocado, .btnReenviarConvocacao, .btnSolicitarConvocacaoSuplente", function () {
        if ($(this).hasClass("disabled")) return;

        var mensagemConfirmacao = $(this).data("mensagemconfirmacao");
        var btnSubmit = $("#" + $(this).data("idbtnsubmit"));

        bootbox.confirm(mensagemConfirmacao, function (result) {
            if (result) btnSubmit.click();
        });
    });
    $(document).on("change", ".checkboxConselheiroOuSuplente", function () {
        if (!this.checked) return;

        if (this.id.indexOf("Suplente") > 0)
            $("#ConvocadosConselheiros_" + apenasNumeros(this.id) + "__ConselheiroSelecionado").prop("checked", false);
        else
            $("#ConvocadosConselheiros_" + apenasNumeros(this.id) + "__ConselheiroSuplenteSelecionado").prop("checked", false);
    });
}(window.jQuery, window, document));

function onChangeTipoProcesso(form) {
    $(".dvAcao").addClass("hide");
    $(".dvProcAdm").addClass("hide");
    $(".dvDocAdm").addClass("hide");
    $(".dvProcAtendimento").addClass("hide");
    $("#AcaoValorID", form).select2("val", "");
    $("#ProcessoAdministrativoID", form).select2("val", "");
    $("#ProcessoAdmDocumentoID", form).select2("val", "");
    $("#ProcessoAtendimentoID", form).select2("val", "");

    var tipoProcessoValorID = $("#TipoProcessoValorID", form).select2("val");
    if (!verificaValor(tipoProcessoValorID)) return;

    $(".dvAcao").removeClass("hide");

    habilitarDropProcessoAdmDocumentoOuProcessoAdministrativo(tipoProcessoValorID, form);
}
function finalizarInserirItem() {
    $("#item-pauta-modal").modal("hide");
    aplicarConfiguracaoCss();
    //inicializarComponentes();
}
function finalizarEditarItem() {
    $("#editar-item-pauta-modal").modal("hide");
    inicializarComponentes();
}
function finalizarReenviarConvocacao() {
    inicializarComponentes();
    $("#modalReenviarConvocacao").modal("hide");
}

function onSuccessCarregarModalReenviar()
{
    inicializarComponentes();
    $("#Texto", "#formModalReenviarConvocacao").ckeditor();
}
function habilitarDropProcessoAdmDocumentoOuProcessoAdministrativo(tipoProcesso, form) {
    switch (tipoProcesso) {
        case "1012":
            $(".dvDocAdm").removeClass("hide");
            $("#ProcessoAdmDocumentoID", form).select2({
                language: "pt-BR",
                placeholder: "Pesquise informando nº Documento ou Título",
                allowClear: true,
                minimumInputLength: 3,
                ajax: {
                    url: window.contentRoot + "ReuniaoPauta/ObterDocumentoPorIDDocOuTituloSelect2Query",
                    dataType: "json",
                    delay: 500,
                    data: function (params) { return { q: params.term, page: params.page }; },
                    processResults: function (data, page) { return { results: data }; },
                    cache: true
                }
            });
            break;
        case "1008":
            $(".dvProcAdm").removeClass("hide");
            $("#ProcessoAdministrativoID", form).select2({
                language: "pt-BR",
                placeholder: "Pesquise informando nº Protocolo ou o CPF ou Nome interessado",
                allowClear: true,
                minimumInputLength: 3,
                ajax: {
                    url: window.contentRoot + "ReuniaoPauta/ObterProcessoPorNumeroProtocoloCpfNomeInteressadoSelect2Query",
                    dataType: "json",
                    delay: 500,
                    data: function (params) { return { q: params.term, page: params.page }; },
                    processResults: function (data, page) { return { results: data }; },
                    cache: true
                }
            });
            break;
        case "1043":
            $(".dvProcAtendimento").removeClass("hide");
            $("#ProcessoAtendimentoID", form).select2({
                language: "pt-BR",
                placeholder: "Pesquise informando nº Protocolo ou o CPF ou Nome interessado",
                allowClear: true,
                minimumInputLength: 3,
                ajax: {
                    url: window.contentRoot + "ReuniaoPauta/ObterProcessoAtendimentoPorNumeroProtocoloCpfNomeSelect2Query",
                    dataType: "json",
                    delay: 500,
                    data: function (params) { return { q: params.term, page: params.page }; },
                    processResults: function (data, page) { return { results: data }; },
                    cache: true
                }
            });
            break;

        default:
    }
}