(function ($, window, document) {
    $(function () {
        $("#ServicoID").select2({ language: "pt-BR", placeholder: "Informe o Serviço", allowClear: true, data: [] });
        $("#AreaInteressadaID").select2({
            language: "pt-BR",
            placeholder: "Informe a Área Interessada",
            allowClear: true,
            minimumInputLength: 3,
            ajax: {
                url: contentRoot + "ProcessoAdministrativo/Select2QueryAreaInteressada",
                dataType: "json",
                delay: 500,
                data: function (params) {
                    return {
                        q: params.term,
                        page: params.page
                    };
                },
                processResults: function (data, page) {
                    return {
                        results: data
                    };
                },
                cache: true
            }
        });
        $(".btnTooltip").tooltip();
        $("#Nome", "#formModalInserirInteressado").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: contentRoot + "ProcessoAdministrativo/PesquisarInteressadoPorNome",
                    type: "GET",
                    dataType: "json",
                    data: { nome: request.term },
                    success: function (data) {
                        response($.map(data,
                            function (item) {
                                return {
                                    label: FormatarCpfCnpj(item.CpfCnpj) + " - " + item.Nome,
                                    value: item.Nome,
                                    CpfCnpj: item.CpfCnpj,
                                    Email: item.Email,
                                    PessoaID: item.PessoaID
                                };
                            }));
                    }
                });
            },
            minLength: 3,
            delay: 2000,
            select: function (event, ui) {
                $("#CpfCnpj", "#formModalInserirInteressado").val(ui.item.CpfCnpj);
                $("#Email", "#formModalInserirInteressado").val(ui.item.Email);
                $("#PessoaID", "#formModalInserirInteressado").val(verificaValor(ui.item.PessoaID) && ui.item.PessoaID !== 0 ? ui.item.PessoaID : "");
            }
        });
        $("#Email", "#formModalInserirInteressado").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: contentRoot + "ProcessoAdministrativo/PesquisarInteressadoPorEmail",
                    type: "GET",
                    dataType: "json",
                    data: { email: request.term },
                    success: function (data) {
                        response($.map(data,
                            function (item) {
                                return {
                                    label: item.Email,
                                    value: item.Email,
                                    CpfCnpj: item.CpfCnpj,
                                    Nome: item.Nome,
                                    PessoaID: item.PessoaID
                                };
                            }));
                    }
                });
            },
            minLength: 3,
            delay: 2000,
            select: function (event, ui) {
                $("#CpfCnpj", "#formModalInserirInteressado").val(ui.item.CpfCnpj);
                $("#Nome", "#formModalInserirInteressado").val(ui.item.Nome);
                $("#PessoaID", "#formModalInserirInteressado").val(verificaValor(ui.item.PessoaID) && ui.item.PessoaID !== 0 ? ui.item.PessoaID : "");
            }
        });

        if (!verificaValor($("#AreaInteressadaID").select2("val")))
            $("#ServicoID").attr("disabled", true);
    });

    $(document).on("change", "#NaturezaProcessoAdministrativo", function () {
        var numeroProtocolo = $("#NumeroProtocolo");
        var dataAutuacao = $("#DataGeracaoProtocolo");

        //Físico
        if (Number(this.value) === 2) {
            numeroProtocolo.attr("disabled", false);
            dataAutuacao.attr("disabled", false);
        } else {
            numeroProtocolo.val("");
            dataAutuacao.val("");

            numeroProtocolo.attr("disabled", true);
            dataAutuacao.attr("disabled", true);
        }
    });
    $(document).on("change", "#AreaInteressadaID", function () {
        var servico = $("#ServicoID");
        servico.select2("val", "");
        servico.attr("disabled", !verificaValor(this.value));

        if (verificaValor(this.value))
            obterServicosAreaInteressada(this.value);
        else
            $("#ServicoID").select2({ language: "pt-BR", placeholder: "Informe o Serviço", allowClear: true, data: [] });
    });
    $(document).on("show.bs.modal", "#modalInserirInteressado", function () {
        $("#CpfCnpj", "#formModalInserirInteressado").val("");
        $("#Nome", "#formModalInserirInteressado").val("");
        $("#Email", "#formModalInserirInteressado").val("");
        $("#PessoaID", "#formModalInserirInteressado").val("");
        bloquearCamposInteressado(false);

        limparAlertDismissible();
    });
    $(document).on("focus", ".inteiro", function () {
        $(this).keypress(somenteNumeros);
    });
    $(document).on("blur", "#CpfCnpj", "#formModalInserirInteressado", function () {

        if (verificaValor(this.value)) {
            $.get(contentRoot + "ProcessoAdministrativo/PesquisarInteressadoPorCpfCnpj", { cpfCnpj: this.value }).success(function (data) {
                if (data.EhValido) {
                    if (verificaValor(data.Nome)) {
                        $("#Nome", "#formModalInserirInteressado").val(data.Nome);
                        $("#Email", "#formModalInserirInteressado").val(data.Email);

                        var temaPessoaID = verificaValor(data.PessoaID) && data.PessoaID !== 0;
                        $("#PessoaID", "#formModalInserirInteressado").val(temaPessoaID ? data.PessoaID : "");
                        bloquearCamposInteressado(temaPessoaID);
                    }
                    else {
                        $("#PessoaID", "#formModalInserirInteressado").val("");
                        bloquearCamposInteressado(false);
                    }
                }
                else {
                    $("#PessoaID", "#formModalInserirInteressado").val("");
                    bloquearCamposInteressado(false);
                    Mensagem({ texto: data.Mensagem, dialog: false, okbutton: false, tipo: "erro", divPai: "modalBodyInserirInteressado" });
                }
            });
        }
        else
            bloquearCamposInteressado(false);
    });
    $(document).on("click", ".btnExcluirInteressado", function () {
        var msginteressado = $(this).data("msginteressado");
        var cpfCnpj = $(this).data("cpfcnpj");

        bootbox.confirm({
            message: msginteressado,
            buttons: { confirm: { label: "Sim", className: "btn-primary" }, cancel: { label: "Não", className: "btn-default" } },
            callback: function (result) {
                if (result) {
                    $.ajax({
                        url: contentRoot + "ProcessoAdministrativo/ExcluirInteressado",
                        data: { cpfCnpj: cpfCnpj, interessados: carregarInteressados() },
                        type: "POST",
                        dataType: "html",
                        success: function (data) {
                            $("#divInteressados").empty().append(data);
                        },
                        error: function (xhr) {
                            error(xhr);
                        }
                    });
                }
            }
        });
    });
    $(document).on("click", "#inserirInteressado", function () {
        var interessado = getFormData($("#formModalInserirInteressado"));

        $.ajax({
            url: contentRoot + "ProcessoAdministrativo/InserirInteressado",
            data: { viewModel: interessado, interessados: carregarInteressados() },
            type: "POST",
            dataType: "html",
            success: function (data) {
                $("#divInteressados").empty().append(data);
                fecharModalInteressado();
            },
            error: function (xhr) {
                error(xhr);
            }
        });
    });
}(window.jQuery, window, document));

function bloquearCamposInteressado(bloquear) {
    $("#Nome", "#formModalInserirInteressado").prop("readonly", bloquear);
    $("#Email", "#formModalInserirInteressado").prop("readonly", bloquear);
}
function fecharModalInteressado() {
    aplicarCSSModal();
    $(".btnTooltip").tooltip();
    $("#modalInserirInteressado").modal("hide");
}
function obterServicosAreaInteressada(areaID) {
    $.get(contentRoot + "ProcessoAdministrativo/ObterServicosAreaInteressada", { areaID: areaID }).success(function (data) {
        $("#ServicoID").empty().select2({ language: "pt-BR", placeholder: "Informe o Serviço", allowClear: true, data: data }).select2("val", "");
    });
}
function carregarInteressados() {
    var interessados = [];

    $(".tdInputInteressado").each(function (indice) {
        var interessado = {
            ProcessoAdmInteressadoID: $("input[name='Interessados[" + indice + "].ProcessoAdmInteressadoID']").val(),
            CpfCnpj: $("input[name='Interessados[" + indice + "].CpfCnpj']").val(),
            Nome: $("input[name='Interessados[" + indice + "].Nome']").val(),
            Email: $("input[name='Interessados[" + indice + "].Email']").val(),
            PessoaID: $("input[name='Interessados[" + indice + "].PessoaID']").val()
        }

        interessados.push(interessado);
    });

    return interessados;
}