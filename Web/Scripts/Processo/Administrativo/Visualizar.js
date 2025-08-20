var rotacionar = 0;

(function ($, window, document) {
    $(function () {
        $(".btnTooltip").tooltip();
        $(".accordionfiltro").find(".collapse").collapse("hide");
    });

    $(document).on("click", ".disabled", function (e) {
        e.preventDefault();
    });
    $(document).on("click", "#btnApontamento", function () {
        if ($(this).hasClass("disabled")) return;

        $("#andamento-modal").modal("show");
    });
    $(document).on("show.bs.modal", "#modalInserirMonitor", function () {
        $("#ProcessoAdministrativoID", "#formModalInserirMonitor").val($("#ProcessoAdministrativoID").val());
        $("#UsuarioID", "#formModalInserirMonitor").select2({
            language: "pt-BR",
            placeholder: "Pesquise informando o Nome, E-mail ou CPF",
            allowClear: true,
            minimumInputLength: 3,
            ajax: {
                url: contentRoot + "ProcessoAdministrativo/ObterUsuariosPorNomeCpfEmailSelect2",
                dataType: "json",
                delay: 500,
                data: function (params) {
                    return { q: params.term, page: params.page };
                },
                processResults: function (data, page) {
                    return { results: data };
                },
                cache: true
            }
        });
        $("#UsuarioID", "#formModalInserirMonitor").select2("val", "");

        limparAlertDismissible();
    });
    $(document).on("show.bs.modal", "#modalInserirUsuarioNivelAcesso", function () {
        $("#ProcessoAdministrativoID", "#formModalUsuarioNivelAcesso").val($("#ProcessoAdministrativoID").val());
        $("#IdsUsuario", "#formModalUsuarioNivelAcesso").select2({
            language: "pt-BR",
            placeholder: "Pesquise informando o Nome, E-mail ou CPF",
            allowClear: true,
            multiple: true,
            minimumInputLength: 3,
            ajax: {
                url: contentRoot + "ProcessoAdministrativo/ObterUsuariosPorNomeCpfEmailSelect2",
                dataType: "json",
                delay: 500,
                data: function (params) {
                    return { q: params.term, page: params.page };
                },
                processResults: function (data, page) {
                    return { results: data };
                },
                cache: true
            }
        });

        limparAlertDismissible();
    });
    $(document).on("click", "#btnReceber", function () {
        if ($(this).hasClass("disabled")) return;

        bootbox.confirm({
            message: "Deseja receber o processo?",
            buttons: {
                confirm: { label: "Sim", className: "btn-primary" },
                cancel: { label: "Não", className: "btn-default" }
            },
            callback: function (result) {
                if (result) {
                    $.ajax({
                        url: contentRoot + "ProcessoAdministrativo/Receber",
                        data: { id: $("#ProcessoAdministrativoID").val() },
                        type: "POST",
                        dataType: "html",
                        success: function (data) {
                            $("#dvDadosProcesso").empty().append(data);
                            aplicarConfiguracaoCss();
                        },
                        error: function (xhr) {
                            error(xhr);
                        }
                    });
                }
            }
        });
    });
    $(document).on("click", "#btnInterromperRemoverImpedimento", function () {
        if ($(this).hasClass("disabled")) return;

        $("#modalInterromperRemoverImpedimento").modal("show");
    });
    $(document).on("show.bs.modal", "#modalInterromperRemoverImpedimento", function () {
        $("#ProcessoAdministrativoID", "#formModalInterromperRemoverImpedimento")
            .val($("#ProcessoAdministrativoID").val());
        $("#Descricao", "#formModalInterromperRemoverImpedimento").val("");
        $.get(contentRoot + "ProcessoAdministrativo/ObterMotivosInterromperRemoverImpedimento",
            { situacaoProcessoAdministrativo: $("#SituacaoValorID").val() }).success(function (data) {
                $("#ProcessoMotivoID", "#formModalInterromperRemoverImpedimento").empty()
                    .select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data })
                    .select2("val", "");
            });

        limparAlertDismissible();
    });
    $(document).on("click", "#btnAnexarProcesso", function () {
        if ($(this).hasClass("disabled")) return;

        $("#modal-anexar-processo").modal("show");
    });
    $(document).on("show.bs.modal", "#modal-anexar-processo", function () {
        $("#ProcessoAdministrativoID", "#formModalAnexarProcesso").val($("#ProcessoAdministrativoID").val());
        $("#NumeroProtocolo", "#formModalAnexarProcesso").val("");

        limparAlertDismissible();
    });
    $(document).on("show.bs.modal", "#modal-relacionar-processo", function () {
        $("#ProcessoAdministrativoID", "#formModalRelacionarProcesso").val($("#ProcessoAdministrativoID").val());
        $("#NumeroProtocolo", "#formModalRelacionarProcesso").val("");

        limparAlertDismissible();
    });
    $(document).on("click", "#btnDesarquivar", function () {
        if ($(this).hasClass("disabled")) return;

        $("#modalDesarquivar").modal("show");
    });
    $(document).on("click", "#btnArquivar", function () {
        if ($(this).hasClass("disabled")) return;

        $("#modalArquivar").modal("show");
    });
    $(document).on("show.bs.modal", "#modalDesarquivar", function () {
        abrirModalArquivarDesarquivar("#formModalDesarquivar");
    });
    $(document).on("show.bs.modal", "#modalArquivar", function () {
        abrirModalArquivarDesarquivar("#formModalArquivar");
    });
    $(document).on("click", ".removerNivelAcesso", function (e) {
        e.preventDefault();
        var usuarioID = $(this).data("usuarioid");
        var processoID = $(this).data("processoid");

        bootbox.confirm({
            message: $(this).data("mensagem"),
            buttons: {
                confirm: { label: "Sim", className: "btn-primary" },
                cancel: { label: "Não", className: "btn-default" }
            },
            callback: function (result) {
                if (result) {
                    $.ajax({
                        url: contentRoot + "ProcessoAdministrativo/ExcluirUsuario",
                        data: { id: processoID, usuarioID: usuarioID },
                        type: "Get",
                        dataType: "html",
                        success: function (data) {
                            $("#dvNiveisacesso").empty().append(data);
                            finalizarExcluirUsuarioNivelAcesso();
                        },
                        error: function (xhr) {
                            bootbox.alert(xhr.responseText);
                        }
                    });
                }
            }
        });
    });
    $(document).on("click", ".removerDocumento", function (e) {
        e.preventDefault();
        var documentoID = $(this).data("documento-id");
        var processoID = $(this).data("processo-id");

        bootbox.confirm({
            message: $(this).data("mensagem"),
            buttons: {
                confirm: { label: "Sim", className: "btn-primary" },
                cancel: { label: "Não", className: "btn-default" }
            },
            callback: function (result) {
                if (result) {
                    $.ajax({
                        url: contentRoot + "ProcessoAdministrativo/ExcluirDocumento",
                        data: { id: processoID, processoDocumentoID: documentoID },
                        type: "Get",
                        dataType: "html",
                        success: function (data) {
                            bootbox.alert(JSON.parse(data).Mensagem);
                            $("ul.infinite-scroll li.active").remove();
                            $('#tab' + documentoID).remove();
                        },
                        error: function (xhr) {
                            bootbox.alert(xhr.responseText);
                        }
                    });
                }
            }
        });
    });
    $(document).on("click", ".removerRelacionamento", function (e) {
        e.preventDefault();
        var relacionamentoID = $(this).data("relacionamento-id");
        var processoID = $(this).data("processo-id");

        bootbox.confirm({
            message: $(this).data("mensagem"),
            buttons: {
                confirm: { label: "Sim", className: "btn-primary" },
                cancel: { label: "Não", className: "btn-default" }
            },
            callback: function (result) {
                if (result) {
                    $.ajax({
                        url: contentRoot + "ProcessoAdministrativo/ExcluirRelacionamento",
                        data: { id: processoID, processoAdmRelacionadoID: relacionamentoID },
                        type: "Get",
                        dataType: "html",
                        success: function (data) {
                            $("#dvRelacionados").empty().append(data);
                            finalizarRequisicaoAjax();
                            aplicarConfiguracaoCss();
                        },
                        error: function (xhr) {
                            bootbox.alert(xhr.responseText);
                        }
                    });
                }
            }
        });
    });
    $(document).on("click", ".removerProcessoAnexo", function (e) {
        e.preventDefault();
        var processoAdministrativoAnexadoID = $(this).data("anexo-id");
        var processoAdministrativoID = $(this).data("processo-id");
        var numeroProtocolo = $(this).data("protocolo");
        bootbox.confirm({
            message: $(this).data("mensagem"),
            buttons: {
                confirm: { label: "Sim", className: "btn-primary" },
                cancel: { label: "Não", className: "btn-default" }
            },
            callback: function (result) {
                if (result) {
                    $.ajax({
                        url: contentRoot + "ProcessoAdministrativo/RemoverProcessoAnexo",
                        data: { processoAdministrativoID: processoAdministrativoID, processoAdministrativoAnexadoID: processoAdministrativoAnexadoID, numeroProtocolo: numeroProtocolo },
                        type: "Get",
                        dataType: "html",
                        success: function (data) {
                            $("#dvDadosProcesso").empty().append(data);
                            finalizarRequisicaoAjax();
                            aplicarConfiguracaoCss();
                        },
                        error: function (xhr) {
                            bootbox.alert(xhr.responseText);
                        }
                    });
                }
            }
        });
    });
    $(document).on("click", "#btnAtribuir", function () {
        if ($(this).hasClass("disabled")) return;

        $("#atribuir-modal").modal("show");
    });
    $(document).on("show.bs.modal", "#atribuir-modal", function () {
        $("#ProcessoAdministrativoID", "#frmAtribuir").val($("#ProcessoAdministrativoID").val());
        $.get(contentRoot + "ProcessoAdministrativo/ObterUsuariosLotadosNaAreaParaAtribuicao",
            { id: $("#ProcessoAdministrativoID").val(), areaid: $("#AreaAtualID").val() }).success(function (data) {
                $("#UsuarioAtribuicaoID", "#frmAtribuir").empty()
                    .select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data })
                    .select2("val", "");
            });

        limparAlertDismissible();
    });
    $(document).on("click", "#btnClassificar", function () {
        if ($(this).hasClass("disabled")) return;

        $("#classificar-modal").modal("show");
    });
    $(document).on("show.bs.modal", "#classificar-modal", function () {
        $("#ProcessoAdministrativoID", "#frmClassificar").val($("#ProcessoAdministrativoID").val());
        $.get(contentRoot + "ProcessoAdministrativo/ObterClassificacoesPorServicoID",
            { id: $("#ServicoID").val() }).success(function (data) {
                $("#ClassificacaoProcessoAdmID", "#frmClassificar").empty()
                    .select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data })
                    .select2("val", "");
            });

        limparAlertDismissible();
    });
    $(document).on("click", ".solicitarAssinatura", function () {
        $.get(contentRoot + "ProcessoAdministrativo/SolicitarAssinatura", { id: $(this).data("processo-id"), documentoID: $(this).data("documento-id") }).success(function (data) {
            $("#dvResultado").empty().append(data);
            $("#modalSolicitarAssinatura").modal("show");
            $("#UsuarioIds", "#formModalSolicitarAssinatura").select2({
                language: "pt-BR",
                placeholder: "Pesquise informando o Nome, E-mail ou CPF",
                allowClear: true,
                multiple: true,
                minimumInputLength: 3,
                ajax: {
                    url: contentRoot + "ProcessoAdministrativo/ObterUsuariosPorNomeCpfEmailSelect2",
                    dataType: "json",
                    delay: 500,
                    data: function (params) {
                        return { q: params.term, page: params.page };
                    },
                    processResults: function (data, page) {
                        return { results: data };
                    },
                    cache: true
                }
            });
            $("#TipoAssinaturaValorID").select2();

            rebindForm("#formModalSolicitarAssinatura");
        });
    });
    $(document).on("click", ".informacaoAssinatura", function () {
        limparAlertDismissible();
        var docID = $(this).data("documento-id");
        $('#formModalInformacaoAssinatura').attr("data-ajax-update", '#tab' +docID);
        $("#InformacaoAssinatura", "#formModalInformacaoAssinatura").val($(this).data("texto"));
        $("#ProcessoAdministrativoID", "#formModalInformacaoAssinatura").val($(this).data("processo-id"));
        $("#ProcessoAdmDocumentoID", "#formModalInformacaoAssinatura").val(docID);
        $("#ProcessoAdmControleAssinaturaID", "#formModalInformacaoAssinatura").val($(this).data("assinatura-id"));
        $("#modalInformacaoAssinatura").modal("show");

    });
    $(document).on("click", "#btnTramitar", function () {
        if ($(this).hasClass("disabled")) return;

        $.get(contentRoot + "ProcessoAdministrativo/PrepararTramite", { id: $("#ProcessoAdministrativoID").val(), areaid: $("#AreaAtualID").val() }).success(function (data) {
            $("#dvResultado").empty().append(data);
            $("#dvResultado").find("select").select2();
            $("#tramitar-modal").modal("show");
            $("#DesejaAcompanharOProcesso").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
            $("#EnviarEmail").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
            rebindForm("#frmTramitar");

            $(document).on("change", "#AreaOrigemID", function () {
                var selected = $(this).val();
                $("#dvUsuarios").empty();
                $("#EnviarEmail").bootstrapSwitch("state", false, true);

                if (verificaValor(selected))
                    $("#dvEnviarEmail").removeClass("hidden");
                else
                    $("#dvEnviarEmail").addClass("hidden");
            });
            $(document).on("switchChange.bootstrapSwitch", "#EnviarEmail", function (event, state) {
                if (state)
                    carregarusuarios();
                else
                    $("#dvUsuarios").empty();
            });
        });
    });
    $(document).on("show.bs.modal", "#modalAssociarTipoPublicacao", function () {
        $("#ProcessoAdministrativoID", "#formModalAssociarTipoPublicacao").val($("#ProcessoAdministrativoID").val());
        $.get(contentRoot + "ProcessoAdministrativo/ObterTipoPublicacoesProcessoAdmAtivas").success(function (data) {
            $("#TipoPublicacaoProcessoAdmID", "#formModalAssociarTipoPublicacao").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
        });

        limparAlertDismissible();
    });
    $(document).on("click", ".btnRotacionar", function () {
        var id = $(this).attr("data-id-img");
        rotacionar += 90;
        if (rotacionar === 360) {
            rotacionar = 0;
        }

        $("#" + id).rotate(rotacionar);
    });
}(window.jQuery, window, document));

function fecharModalMonitor() {
    $("#modalInserirMonitor").modal("hide");
    aplicarConfiguracaoCss();
}
function finalizarInformacaoAssinatura() {
    $("#modalInformacaoAssinatura").modal("hide");
    aplicarConfiguracaoCss();
}
function finalizarSolicitacaoAssinatura() {
    $("#modalSolicitarAssinatura").modal("hide");
    aplicarConfiguracaoCss();
}
function finalizarDocumentoProcessoAdm() {
    finalizarRequisicaoAjax();
    aplicarConfiguracaoCss();
}
function finalizarUsuarioNivelAcesso() {
    $("#modalInserirUsuarioNivelAcesso").modal("hide");
    $("#IdsUsuario", "#formModalUsuarioNivelAcesso").select2("val", "");
    aplicarConfiguracaoCss();
}
function finalizarExcluirUsuarioNivelAcesso() {
    if ($("#RedirecionarIndex").length && $("#RedirecionarIndex").val() === "True")
        window.location = contentRoot + "ProcessoAdministrativo/Index";

    aplicarConfiguracaoCss();
}
function finalizarInterromperRemoverImpedimento() {
    $("#modalInterromperRemoverImpedimento").modal("hide");
    aplicarConfiguracaoCss();
}
function finalizarArquivarDesarquivar() {
    $("#modalArquivar").modal("hide");
    $("#modalDesarquivar").modal("hide");
    aplicarConfiguracaoCss();
}
function finalizarAtribuicao() {
    $("#atribuir-modal").modal("hide");
    aplicarConfiguracaoCss();
}
function finalizarClassificacao() {
    $("#classificar-modal").modal("hide");
    aplicarConfiguracaoCss();
}
function finalizarAndamento() {
    $("#Descricao", "#frmAndamento").val("");
    $("#andamento-modal").modal("hide");
    aplicarConfiguracaoCss();
}
function finalizarAnexarProcesso() {
    $("#NumeroProtocolo", "#formModalAnexarProcesso").val("");
    $("#modal-anexar-processo").modal("hide");
    aplicarConfiguracaoCss();
}
function finalizarRelacionarProcesso() {
    $("#NumeroProtocolo", "#formModalRelacionarProcesso").val("");
    $("#modal-relacionar-processo").modal("hide");
    aplicarConfiguracaoCss();
}
function selecionarTodosUsuarios(source) {
    checkboxes = document.getElementsByClassName("clUsuario");
    for (var i in checkboxes) {
        if (source) {
            $(checkboxes[i]).parent().addClass("active");
        } else {
            $(checkboxes[i]).parent().removeClass("active");
        }
        checkboxes[i].checked = source;
    }
}
function finalizarTramite() {
    $("#tramitar-modal").modal("hide");
    window.location = contentRoot + "ProcessoAdministrativo/Index";
}
function carregarusuarios() {
    $("#dvUsuarios").load(contentRoot + "ProcessoAdministrativo/ObterUsuarios", { areaID: $("#AreaOrigemID").val() }, function () {
        $("#todosUsuarios").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
        $("#todosUsuarios").on("switchChange.bootstrapSwitch", function (event, state) {
            selecionarTodosUsuarios(state);
        });
    });
}
function fecharModalTipoPublicacao() {
    $("#modalAssociarTipoPublicacao").modal("hide");
    aplicarConfiguracaoCss();
}
function abrirModalArquivarDesarquivar(formModal) {
    $("#ProcessoAdministrativoID", formModal).val($("#ProcessoAdministrativoID").val());
    $("#Descricao", formModal).val("");
    $.get(contentRoot + "ProcessoAdministrativo/ObterMotivosArquivarDesarquivar", { situacaoProcessoAdministrativo: $("#SituacaoValorID").val() }).success(function (data) {
        $("#ProcessoMotivoID", formModal).empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
    });

    limparAlertDismissible();
}