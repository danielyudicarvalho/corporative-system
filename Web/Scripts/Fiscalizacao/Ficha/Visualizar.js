(function ($, window, document) {
    $(function () {
        CKEDITOR.config.readOnly = true;
        $("#Observacao").ckeditor();
    });

    $(document).on("show.bs.modal", "#modalAtualizarSituacao", function () {
        $("#SituacaoValorID", "#formModalAtualizarSituacao").select2("val", "");
        $("#SituacaoValorID", "#formModalAtualizarSituacao").find("option").each(function (index, element) {
            $(element).prop("disabled", Number(element.value) === Number($("#SituacaoAtualValorID").val()));
        });
        $("#SituacaoValorID", "#formModalAtualizarSituacao").select2();

        limparAlertDismissible();
    });

    $(document).on("show.bs.modal", "#modalAnalisarConclusao", function () {
        $("#Decisao", "#formModalAnalisarConclusao").select2("val", "");
        //$("#Decisao", "#formModalAnalisarConclusao").find("option").each(function (index, element) {
        //    $(element).prop("disabled", Number(element.value) === Number($("#SituacaoAtualValorID").val()));
        //});
        //$("#Decisao", "#formModalAnalisarConclusao").select2();

        limparAlertDismissible();
    });


    $(document).on("change", "#Decisao", function () {

        var divFormAtualizarSituacao = $("#dvAnaliseJustificativa");
        var valor = this.value;
        divFormAtualizarSituacao.empty();
        if (!verificaValor(valor) || valor == 1) {            
            return;
        }

        divFormAtualizarSituacao.load(window.contentRoot + "FichaVisita/CarregarMotivosAnalisaSituacao", function () {

            rebindForm("#formModalAnalisarConclusao");
        });
    });




    $(document).on("change", "#SituacaoValorID", function () {
        //AGUARDANDO_DECISÃO_DA_CÂMARA = 593
        var divFormAtualizarSituacao = $("#divFormAtualizarSituacao");
        var valor = this.value;

        $("#modalAtualizarSituacao").children(":first").addClass("modal-lg");

        if (!verificaValor(valor)) {
            divFormAtualizarSituacao.empty();
            return;
        }

        divFormAtualizarSituacao.load(window.contentRoot + "FichaVisita/CarregarViewAtualizarSituacao", { id: $("#FichaVisitaID").val(), situacao: Number(valor) }, function () {


            if (Number(valor) === 593) {
                $("#IncluirAnexosFichaVisita, #IncluirPdfFichaVisita").bootstrapSwitch();

                if (verificaValor($("#ProcessoAdministrativoID").val())) return;
                $("#NumeroProcessoAdministrativo").mask("9999/999999-9");
            }

            if ($("#MotivoFiscalizacaoID").length > 0)
                $("#MotivoFiscalizacaoID").select2();
            rebindForm("#formModalAtualizarSituacao");
        });
    });
    $(document).on("click", ".visualizarDocumento", function (e) {
        e.preventDefault();
        $("#tituloDocumento").html($(this).data("documento-titulo") + " (Id: <b>" + $(this).data("processoadmdocumentoid") + "</b>)");
        $("#textoDocumento").empty().append($(this).data("documento-texto"));

        $("#modal-visualizar-documento").modal("show");
    });
}(window.jQuery, window, document));

function finalizarAtualizarSituacao() {
    inicializarComponentes();
    $("#modalAtualizarSituacao").modal("hide");
}

function finalizarAnalisarConclusao() {
    inicializarComponentes();
    $("#modalAnalisarConclusao").modal("hide");
}