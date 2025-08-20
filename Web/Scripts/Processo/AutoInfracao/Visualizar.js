var ESituacaoPenalidade = Object.freeze({ Arquivamento: 585, Nulidade: 734, DECLARAR_SE_IMPEDIDO: 735, DILIGÊNCIA: 279 });

(function ($, window, document) {
    Globalize.culture("pt-BR");
    $.validator.methods.number = function (value, element) {
        return this.optional(element) || !isNaN(Globalize.parseFloat(value));
    };
    $.extend($.validator.methods, {
        range: function (value, element, param) {
            //Use the Globalization plugin to parse the value
            var val = $.global.parseFloat(value);
            return this.optional(element) || val >= param[0] && val <= param[1];
        }
    });
    CKEDITOR.config.readOnly = true;

    // The DOM is ready!
    $(function () {
        $(".btnTooltip").tooltip();
        $(".collapse").collapse("hide");

        configurarCamposTextAreaParaCkeditor();
    });

    $(document).on("click", ".disabled", function (e) {
        e.preventDefault();
    });
    $(document).on("click", ".btnVisualizarJulgamento", function () {
        $("#tabProcessoAutoInfracao a[href='#julgamentos']").tab("show");
        $("#collapseJulgamento" + $(this).data("processoaijulgamentoid")).collapse("show");
    });
    $(document).on("click", ".btnVisualizarConfissaoDivida", function () {
        $("#tabProcessoAutoInfracao a[href='#confissaodivida']").tab("show");
    });
    $("#tabProcessoAutoInfracao a").click(function () {
        $(".collapse").collapse("hide");
    });
    $(document).on("click", "#btnAtualizarSituacao", function () {
        if ($(this).hasClass("disabled")) return;

        $("#atualizarSituacaoProcessoAIModal").modal("show");
    });
    $(document).on("show.bs.modal", "#atualizarSituacaoProcessoAIModal", function () {
        $("#ProcessoAutoInfracaoID", "#formModalAtualizarSituacaoProcessoAI").val($("#ProcessoAutoInfracaoID").val());
        $("#SituacaoProcessoAIValorID", "#formModalAtualizarSituacaoProcessoAI").select2("val", "");
        $("#ProcessoMotivoID", "#formModalAtualizarSituacaoProcessoAI").select2("val", "");
        $("#Justificativa", "#formModalAtualizarSituacaoProcessoAI").val("");

        limparAlertDismissible();
    });
    $(document).on("click", "#btnAlterarTipoProcesso", function () {
        if ($(this).hasClass("disabled")) return;

        $("#alterarTipoProcessoAIModal").modal("show");
    });
    $(document).on("show.bs.modal", "#alterarTipoProcessoAIModal", function () {
        $("#ProcessoAutoInfracaoID", "#formModalAlterarTipoProcessoAI").val($("#ProcessoAutoInfracaoID").val());
        $("#TipoProcessoValorID", "#formModalAlterarTipoProcessoAI").find("option").each(function (index, element) {
            $(element).prop("disabled", Number(element.value) === Number($("#TipoProcessoAtualValorID").val()));
        });

        $("#TipoProcessoValorID", "#formModalAlterarTipoProcessoAI").select2();
        $("#TipoProcessoValorID", "#formModalAlterarTipoProcessoAI").select2("val", "");

        limparAlertDismissible();
    });
    $(document).on("show.bs.modal", "#gerar2viaboletomodal", function () {
        $("#ProcessoAutoInfracaoID", "#form2ViaBoleto").val($("#ProcessoAutoInfracaoID").val());
        $("#DataVencimentoBoleto", "#form2ViaBoleto").val("");

        limparAlertDismissible();
    });
    $(document).on("change", "#SituacaoProcessoAIValorID", function () {
        //598 REANÁLISE
        //144 ARQUIVADO
        //594 APRESENTAR RECURSO
        //736 NULIDADE

        if (!verificaValor(this.value))
            exibirJustificativaMotivo(false, this.value);
        else
            exibirJustificativaMotivo(Number(this.value) === 144 || Number(this.value) === 598 || Number(this.value) === 736, this.value);

        function exibirJustificativaMotivo(exibirJustificativaMotivo, situacao) {
            $("#ProcessoMotivoID", "#formModalAtualizarSituacaoProcessoAI").select2("val", "");
            $("#Justificativa", "#formModalAtualizarSituacaoProcessoAI").val("");

            if ($("#divMsgRecursoApresentado").length > 0) {
                if (Number(situacao) === 594)
                    $("#divMsgRecursoApresentado").show("slow");
                else
                    $("#divMsgRecursoApresentado").hide("slow");
            }

            if (exibirJustificativaMotivo) {
                if (Number(situacao) !== 736) {
                    $("#spanProcessoMotivoDescricaoNulidade").hide("slow");
                    $("#divProcessoMotivoID").show("slow");

                    $.get(window.contentRoot + "ProcessoAutoInfracao/Select2QueryMotivosAtualizarSituacao", { situacaoProcessoAutoInfracao: situacao }).success(function (data) {
                        $("#ProcessoMotivoID", "#formModalAtualizarSituacaoProcessoAI").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
                    });
                } else {
                    $("#spanProcessoMotivoDescricaoNulidade").show("slow");
                    $("#divProcessoMotivoID").hide("slow");
                    $.get(window.contentRoot + "ProcessoAutoInfracao/ObterProcessoMotivoNulidadeUltimoJulgamento", { id: $("#ProcessoAutoInfracaoID").val() }).success(function (data) {
                        $("#spanProcessoMotivoDescricaoNulidade").text(data);
                    });
                }

                $(".divJustificativaProcessoMotivoID").show("slow");
            }
            else
                $(".divJustificativaProcessoMotivoID").hide("slow");
        }
    });
    $(document).on("click", ".btnAlterarNossoNumeroParcelaConfissaoDivida", function () {
        if ($(this).hasClass("disabled")) return;

        var processoautoinfracaoid = $(this).data("processoautoinfracaoid");
        var numero = $(this).data("numero");
        var nossonumero = $(this).data("nossonumero");

        bootbox.confirm("Deseja realmente alterar o nosso número " + nossonumero + "?", function (result) {
            if (result) {
                $("#ProcessoAutoInfracaoID", "#formModalAlterarNossoNumeroParcelaConfissaoDivida").val(processoautoinfracaoid);
                $("#Numero", "#formModalAlterarNossoNumeroParcelaConfissaoDivida").val(numero);
                $("#Valor", "#formModalAlterarNossoNumeroParcelaConfissaoDivida").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 18, centsLimit: 2, thousandsSeparator: "", centsSeparator: "," });
                $("#DataVencimento", "#formModalAlterarNossoNumeroParcelaConfissaoDivida").prop("disabled", true);
                $("#Valor", "#formModalAlterarNossoNumeroParcelaConfissaoDivida").prop("disabled", true);
                $("#Valor", "#formModalAlterarNossoNumeroParcelaConfissaoDivida").val("");
                $("#DataVencimento", "#formModalAlterarNossoNumeroParcelaConfissaoDivida").val("");
                $("#NossoNumero", "#formModalAlterarNossoNumeroParcelaConfissaoDivida").val("");
                $("#alterarNossoNumeroParcelaConfissaoDividaModal h4").html("Alterar Nosso Número <b>" + nossonumero + "</b>");
                configurarCalendario($("#DataVencimento", "#formModalAlterarNossoNumeroParcelaConfissaoDivida"));
                rebindForm("#formModalAlterarNossoNumeroParcelaConfissaoDivida");
                $("#alterarNossoNumeroParcelaConfissaoDividaModal").modal("show");

                limparAlertDismissible();
            }
        });
    });
    $(document).on("change", $("#NossoNumero", "#formModalAlterarNossoNumeroParcelaConfissaoDivida"), function () {
        var nossoNumero = $("#NossoNumero", "#formModalAlterarNossoNumeroParcelaConfissaoDivida").val();
        $("#Valor", "#formModalAlterarNossoNumeroParcelaConfissaoDivida").prop("disabled", !verificaValor(nossoNumero));
        $("#DataVencimento", "#formModalAlterarNossoNumeroParcelaConfissaoDivida").prop("disabled", !verificaValor(nossoNumero));

        if (verificaValor(nossoNumero)) {
            $.get(window.contentRoot + "ProcessoAutoInfracao/ObterBoletoAutuadoPorNossoNumero", { numeroParcela: $("#Numero", "#formModalAlterarNossoNumeroParcelaConfissaoDivida").val(), nossoNumero: nossoNumero, processoAutoInfracaoID: $("#ProcessoAutoInfracaoID").val() }).success(function (data) {
                if (data.EhValido) {
                    $("#Valor", "#formModalAlterarNossoNumeroParcelaConfissaoDivida").val(data.Valor);
                    $("#Valor", "#formModalAlterarNossoNumeroParcelaConfissaoDivida").focus();
                    $("#DataVencimento", "#formModalAlterarNossoNumeroParcelaConfissaoDivida").val(data.DataVencimento);
                } else {
                    $("#Valor", "#formModalAlterarNossoNumeroParcelaConfissaoDivida").val("");
                    $("#DataVencimento", "#formModalAlterarNossoNumeroParcelaConfissaoDivida").val("");
                    bootbox.alert(data.Mensagem);
                }
            });
        }
        else {
            $("#Valor", "#formModalAlterarNossoNumeroParcelaConfissaoDivida").val("");
            $("#DataVencimento", "#formModalAlterarNossoNumeroParcelaConfissaoDivida").val("");
        }
    });
    $(document).on("click", "#btnDistribuirProcesso", function () {
        if ($(this).hasClass("disabled")) return;

        if ($(this).data("possuiinstrucaotecnica") === "Sim") {
            $("#modal-distribuir").modal("show");
        } else {
            bootbox.dialog({
                message: "Processo não possui instrução técnica, tem certeza que deseja continuar com a distribuição?",
                //title: "Custom title",
                buttons: {
                    success: { label: "OK", className: "btn-primary", callback: function () { $("#modal-distribuir").modal("show"); } },
                    cancel: { label: "Cancelar", className: "btn-default", callback: function () { return; } }
                }
            });
        }
    });
    $(document).on("show.bs.modal", "#modal-distribuir", function () {
        $("#AreaAtualID", "#formModalDistribuirProcessoAI").val($("#btnDistribuirProcesso").data("areaatualid"));
        $("#ProcessoAutoInfracaoID", "#formModalDistribuirProcessoAI").val($("#btnDistribuirProcesso").data("processoautoinfracaoid"));
        $("#ProcessoAIJulgamentoID", "#formModalDistribuirProcessoAI").val($("#btnDistribuirProcesso").data("processoaijulgamentoid"));

        $.get(window.contentRoot + "ProcessoAutoInfracao/ObterRelatoresPorArea", { areaID: $("#AreaAtualID", "#formModalDistribuirProcessoAI").val() }).success(function (data) {
            $("#RelatorPessoaID", "#formModalDistribuirProcessoAI").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
        });

        limparAlertDismissible();
    });
    $(document).on("click", "#btnDistribuirProcessoInstrucaoTecnica", function () {
        if ($(this).hasClass("disabled")) return;

        $("#modal-distribuir-instrucao").modal("show");
    });
    $(document).on("show.bs.modal", "#modal-distribuir-instrucao", function () {
        $("#ProcessoAutoInfracaoID", "#formModalDistribuirInstrucaoTecnica").val($("#btnDistribuirProcessoInstrucaoTecnica").data("processoautoinfracaoid"));
        $("#ProcessoAIJulgamentoID", "#formModalDistribuirInstrucaoTecnica").val($("#btnDistribuirProcessoInstrucaoTecnica").data("processoaijulgamentoid"));

        $.get(window.contentRoot + "ProcessoAutoInfracao/ObterAcessoresTecnicos").success(function (data) {
            $("#AnalistaTecnicoPessoaID", "#formModalDistribuirInstrucaoTecnica").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
        });

        //limparAlertDismissible();
    });
    $(document).on("click", ".btnGerarSegundaViaBoletoParcelaConfissaoDivida", function () {
        if ($(this).hasClass("disabled")) return;

        var processoautoinfracaoid = $(this).data("processoautoinfracaoid");
        var numero = $(this).data("numero");
        var nossonumero = $(this).data("nossonumero");

        bootbox.confirm("Deseja gerar 2ª via do boleto da parcela " + numero + " com o nosso número " + nossonumero + "?", function (result) {
            if (result) {
                $("#ProcessoAutoInfracaoID", "#formModalGerarSegundaViaBoletoParcelaConfissaoDivida").val(processoautoinfracaoid);
                $("#Numero", "#formModalGerarSegundaViaBoletoParcelaConfissaoDivida").val(numero);
                $("#DataVencimento", "#formModalGerarSegundaViaBoletoParcelaConfissaoDivida").val("");
                $("#gerarSegundaViaBoletoParcelaConfissaoDividaModal h4").html("Gerar 2ª Via do Boleto <b>" + nossonumero + "</b>");
                configurarCalendario($("#DataVencimento", "#formModalGerarSegundaViaBoletoParcelaConfissaoDivida"));
                rebindForm("#formModalGerarSegundaViaBoletoParcelaConfissaoDivida");
                $("#gerarSegundaViaBoletoParcelaConfissaoDividaModal").modal("show");

                limparAlertDismissible();
            }
        });
    });
    $(document).on("click", "#btnEnviarProcessoAIParaJulgamento", function () {
        if ($(this).hasClass("disabled")) return;

        $("#enviarProcessoAIParaJulgamentoModal").modal("show");
    });
    $(document).on("show.bs.modal", "#enviarProcessoAIParaJulgamentoModal", function () {
        $("#modalBodyEnviarProcessoAIParaJulgamentoModal").empty().load(window.contentRoot + "ProcessoAutoInfracao/CarregarModalEnviarProcessoAIParaJulgamento", { id: $("#ProcessoAutoInfracaoID").val() }, function () {
            rebindForm("#formModalEnviarProcessoAIParaJulgamento");
            $("#modalBodyEnviarProcessoAIParaJulgamentoModal").find("select").select2();
        });

        limparAlertDismissible();
    });
    $(document).on("click", "#btnEnviarProcessoAIParaJulgamentoModal", function () {
        if ($("#formModalEnviarProcessoAIParaJulgamento").length > 0)
            $("#formModalEnviarProcessoAIParaJulgamento").submit();
    });
    $(document).on("click", "#btnGerarOficio", function () {
        if ($(this).hasClass("disabled")) return;

        $("#gerarOficioModal").modal("show");
    });
    $(document).on("hide.bs.modal", "#gerarOficioModal", function () {
        CKEDITOR.config.readOnly = true;
    });
    $(document).on("show.bs.modal", "#gerarOficioModal", function () {
        $("#btnSalvarOficioJulgamentoModal, #btnSalvarEmitindoOficioJulgamentoModal").hide("slow");
        $("#modalBodyGerarOficioModal").empty().load(window.contentRoot + "ProcessoAutoInfracao/CarregarModalGerarOficioJulgamento", { id: $("#ProcessoAutoInfracaoID").val() }, function () {
            CKEDITOR.config.readOnly = false;
            if ($("#formGerarOficioJulgamento").length > 0) {
                rebindForm("#formGerarOficioJulgamento");
                $("#Oficio", "#formGerarOficioJulgamento").ckeditor({ width: "100%", height: 500 });
                $("#btnSalvarOficioJulgamentoModal, #btnSalvarEmitindoOficioJulgamentoModal").show("slow");
            }
        });

        limparAlertDismissible();
    });
    $(document).on("click", "#btnSalvarOficioJulgamentoModal", function () {
        $("#ProcessoAutoInfracaoID", "#formModalSalvarOficioJulgamento").val($("#ProcessoAutoInfracaoID").val());
        $("#Oficio", "#formModalSalvarOficioJulgamento").val($("#Oficio", "#formGerarOficioJulgamento").val());
        $("#formModalSalvarOficioJulgamento").submit();
    });
    $(document).on("click", "#btnSalvarEmitindoOficioJulgamentoModal", function () {
        $("#ProcessoAutoInfracaoID", "#formModalSalvarEmitindoOficioJulgamento").val($("#ProcessoAutoInfracaoID").val());
        $("#Oficio", "#formModalSalvarEmitindoOficioJulgamento").val($("#Oficio", "#formGerarOficioJulgamento").val());

        if ($("#UsuarioDeveAssinarID", "#formGerarOficioJulgamento").length === 0) {
            $("#divControleAssinaturaOficio").empty().load(window.contentRoot + "ProcessoAutoInfracao/CarregarControleAssinaturaGerarEmitindoOficioJulgamento", null, function () {
                $("#divControleAssinaturaOficio").find("select").select2();
                rebindForm("#formGerarOficioJulgamento");
                $("#modalBodyGerarOficioModal").animate({ scrollTop: $("#modalBodyGerarOficioModal").height() + 100 }, 100);
            });
            return;
        }

        $("#UsuarioDeveAssinarID", "#formModalSalvarEmitindoOficioJulgamento").val($("#UsuarioDeveAssinarID", "#formGerarOficioJulgamento").select2("val"));
        $("#TipoAssinaturaValorID", "#formModalSalvarEmitindoOficioJulgamento").val($("#TipoAssinaturaValorID", "#formGerarOficioJulgamento").select2("val"));
        $("#formModalSalvarEmitindoOficioJulgamento").submit();
    });
    $(document).on("click", "#btnCancelarTermoConfissaoDivida", function () {
        if ($(this).hasClass("disabled")) return;

        bootbox.confirm("Deseja realmente cancelar o Termo de Confissão de Dívida?", function (result) {
            if (result) {
                window.location.href = window.contentRoot + "ProcessoAutoInfracao/CancelarConfissao/" + $("#ProcessoAutoInfracaoID").val();
                $.blockUI();
            }
        });
    });
    $(document).on("click", "#btnGerarTituloFinanceiro", function () {
        if ($(this).hasClass("disabled")) return;

        var descricaoprocessoaiinstanciajulgadora = $(this).data("descricaoprocessoaiinstanciajulgadora");
        var nivelinstancia = $(this).data("nivelinstancia");
        var situacaopenalidade = $(this).data("situacaopenalidade");

        bootbox.confirm("Deseja realmente gerar o título financeiro da decisão " + descricaoprocessoaiinstanciajulgadora + " em " + nivelinstancia + " da/o " + situacaopenalidade + "?", function (result) {
            if (result) {
                window.location.href = window.contentRoot + "ProcessoAutoInfracao/GerarTituloFinanceiro/" + $("#ProcessoAutoInfracaoID").val();
                $.blockUI();
            }
        });
    });
    $(document).on("click", "#btnGerarSegundaViaBoleto", function () {
        if ($(this).hasClass("disabled")) return;

        $("#gerar2viaboletomodal").modal("show");
    });
    $(document).on("click", "#btnBloquearDesbloquearCertidao", function () {
        if ($(this).hasClass("disabled")) return;

        var mensagconfirmacao = $(this).data("mensagconfirmacao");
        bootbox.confirm(mensagconfirmacao, function (result) {
            if (result) {
                window.location.href = window.contentRoot + "ProcessoAutoInfracao/BloquearDesbloquearCertidao/" + $("#ProcessoAutoInfracaoID").val();
                $.blockUI();
            }
        });
    });
    $(document).on("click", ".visualizarRelato, .visualizarOficio, .visualizarInstrucaoTecnica", function () {
        $("#tituloDocumento").empty().append($(this).data("titulo"));
        $("#textoDocumento").empty().append($(this).data("texto"));

        $("#modal-visualizar-documento").modal("show");
    });
    $(document).on("click", "#btnTransferirJulgamento", function () {
        if ($(this).hasClass("disabled")) return;

        $("#transferirJulgamentoModal").modal("show");
    });
    $(document).on("show.bs.modal", "#transferirJulgamentoModal", function () {
        limparAlertDismissible();

        $("#formModalTransferirJulgamento").empty().load(window.contentRoot + "ProcessoAutoInfracao/CarregarModalParaTransferirJulgamento", { id: $("#ProcessoAutoInfracaoID").val() }, function () {
            $("#formModalTransferirJulgamento").find("select").select2();
            rebindForm($("#formModalTransferirJulgamento"));
        });
    });
    $(document).on("click", "#btnAlterarModalidade", function () {
        $("#modalBodyAlterarModalidade").empty();
        if ($(this).hasClass("disabled")) return;

        bootbox.confirm("Deseja realmente alterar a modalidade do processo de auto de infração?", function (result) {
            if (!result) return;

            $("#modalBodyAlterarModalidade").load(window.contentRoot + "ProcessoAutoInfracao/CarregarFormModalAlterarModalidade", { id: $("#ProcessoAutoInfracaoID").val() }, function () {
                $("#ModalidadeValorID", "#formModalAlterarModalidadeAI").find("option").each(function (index, element) {
                    $(element).prop("disabled", Number(element.value) === Number($("#ModalidadeAtualValorID").val()));
                });

                $("#modalBodyAlterarModalidade").find("select").select2();
                rebindForm("#formModalAlterarModalidadeAI");
                $("#alterarModalidadeAIModal").modal("show");
            });
        });
    });
    $(document).on("click", "#btnAlterarSituacaoRelato", function () {
        var divModalBody = $("#modalBodyAlterarSituacaoRelato");
        if ($(this).hasClass("disabled")) return;

        divModalBody.load(window.contentRoot + "ProcessoAutoInfracao/CarregarFormModalAlterarSituacaoRelato", { id: $("#ProcessoAutoInfracaoID").val() }, function () {
            $("#SituacaoRelatoValorID", "#formModalAlterarSituacaoRelato").find("option").each(function (index, element) {
                $(element).prop("disabled", Number(element.value) === Number($("#SituacaoAtualRelatoValorID").val()));
            });

            divModalBody.find("select").select2();
            rebindForm("#formModalAlterarSituacaoRelato");
            $("#alterarSituacaoRelatoModal").modal("show");
        });
    });
    $(document).on("change", "#SituacaoRelatoValorID", function () {
        var select = $("#ProcessoMotivoAlterarSituacaoID", "#formModalAlterarSituacaoRelato");
        select.empty();

        if (!verificaValor(this.value)) {
            select.select2().select2("val", "");
            return;
        }

        $.get(window.contentRoot + "ProcessoAutoInfracao/Select2MotivosPorSituacaoProcessoAIJulgamentoRelator", { situacao: this.value }).success(function (data) {
            select.select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
        });
    });
    $(document).on("click", "#btnAlterarSituacaoJulgamento", function () {
        var divModalBody = $("#modalBodyAlterarSituacaoJulgamento");
        if ($(this).hasClass("disabled")) return;

        divModalBody.load(window.contentRoot + "ProcessoAutoInfracao/CarregarFormModalAlterarSituacaoJulgamento", { id: $("#ProcessoAutoInfracaoID").val() }, function () {
            $("#NovaSituacaoPenalidadeValorID", "#formModalAlterarSituacaoJulgamento").find("option").each(function (index, element) {
                $(element).prop("disabled", Number(element.value) === Number($("#SituacaoAtualPenalidadeValorID").val()) && Number(element.value) !== ESituacaoPenalidade.Nulidade);
            });
            $("#NovoProcessoMotivoID", "#formModalAlterarSituacaoJulgamento").find("option").each(function (index, element) {
                $(element).prop("disabled", Number(element.value) === Number($("#ProcessoMotivoAtualID").val()));
            });

            divModalBody.find("select").select2();
            rebindForm("#formModalAlterarSituacaoJulgamento");
            $("#alterarSituacaoJulgamentoModal").modal("show");
        });
    });
    $(document).on("change", "#NovaSituacaoPenalidadeValorID", function () {
        if (verificaValor(this.value) && (Number(this.value) === ESituacaoPenalidade.Nulidade || Number(this.value) === ESituacaoPenalidade.Arquivamento)) {
            $.get(window.contentRoot + "ProcessoAutoInfracao/Select2MotivosPorSituacaoProcessoAIJulgamentoRelator", { situacao: this.value }).success(function (data) {
                $("#NovoProcessoMotivoID", "#formModalAlterarSituacaoJulgamento").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
            });
            $("#divNovoProcessoMotivo").show("slow");
        }
        else {
            $("#NovoProcessoMotivoID", "#formModalAlterarSituacaoJulgamento").select2("val", "");
            $("#divNovoProcessoMotivo").hide("slow");
        }
    });
}(window.jQuery, window, document));

function finalizarFechandoModal(idmodal) {
    $("#" + idmodal).modal("hide");
    $(".modal-backdrop.fade.in").remove();
    aplicarConfiguracaoCss();
    configurarCamposTextAreaParaCkeditor();
}
function configurarCamposTextAreaParaCkeditor() {
    if ($(".JustificativaRecursoTextArea").length > 0) {
        $(".JustificativaRecursoTextArea").ckeditor({
            removeButtons: "Underline,JustifyCenter,Bold,Italic,Underline,Strike,Subscript,Superscript,RemoveFormat,Cut,Copy,Paste,PasteText,PasteFromWord,Undo,Redo,About,Link,Unlink,Anchor,Styles,Format,Font,FontSize,SpecialChar,TableTools,Tab,Table,Image,NumberedList,BulletedList,Outdent,Indent,Blockquote,CreateDiv,JustifyLeft,JustifyRight,JustifyBlock,BidiLtr,BidiRtl,InsertPre,a11yhelp,Scayt,wsc,HorizontalRule,spellchecker"
        });
    }

    if ($("textarea[name='TextoJustificativaSituacaoRelato']").length > 0) {
        $("textarea[name='TextoJustificativaSituacaoRelato']").ckeditor({
            removeButtons: "Underline,JustifyCenter,Bold,Italic,Underline,Strike,Subscript,Superscript,RemoveFormat,Cut,Copy,Paste,PasteText,PasteFromWord,Undo,Redo,About,Link,Unlink,Anchor,Styles,Format,Font,FontSize,SpecialChar,TableTools,Tab,Table,Image,NumberedList,BulletedList,Outdent,Indent,Blockquote,CreateDiv,JustifyLeft,JustifyRight,JustifyBlock,BidiLtr,BidiRtl,InsertPre,a11yhelp,Scayt,wsc,HorizontalRule,spellchecker"
        });
    }
}