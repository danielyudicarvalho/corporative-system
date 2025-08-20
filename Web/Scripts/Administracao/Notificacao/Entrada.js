var ids = [];

$(document).ready(function () {
    finalizarConsultaNotificacaoCaixaEntrda();
});

function excluirSelecionados() {
    $("#dvGridNotificacoes").load(contentRoot + "Notificacao/ExculirNtoificacoes",
        { ids: ids },
        function () {
            finalizarConsultaNotificacaoCaixaEntrda();
        });
}

function marcarComoLidaSelecionadas() {
    $("#dvGridNotificacoes").load(contentRoot + "Notificacao/MarcarLidaNotificacoes",
        { ids: ids },
        function () {
            finalizarConsultaNotificacaoCaixaEntrda();
        });
}

function finalizarConsultaNotificacaoCaixaEntrda() {

    finalizarRequisicaoAjax();

    if ($("#todasNotificacoes").length) {
        $("#todasNotificacoes").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
        $("#todasNotificacoes").on("switchChange.bootstrapSwitch",
            function (event, state) {
                selecionarTodasNotificacoes(state, "ckbNotificacao");
            });
    }

    $('.panel-collapse').on('shown.bs.collapse', function () {
        var id = $(this).attr("data-id-notificaco");
        var dv = $('#' + id + '_dvPanel');
        if (dv.length && dv.hasClass("panel-warning")) {
            $.getJSON(contentRoot + "Notificacao/Atualizar", { id: id }).success(function(data) {
                if (data === true)
                    dv.removeClass("panel-warning").addClass("panel-default");
            });
        }
    });

    $("#btnLidaSelecionadas").on("click", function () {
        $('#btnLidaSelecionadas').prop('disabled', true);

        checkboxes = $(".ckb:checked");

        if (checkboxes.length === 0) {
            bootbox.alert("Selecione ao menos uma notificação para marcar como lida!");
            $('#btnLidaSelecionadas').prop('disabled', false);
            return;
        }

        ids = [];

        $.each(checkboxes,
            function () {
                ids.push($(this).val());
            });

        bootbox.dialog({
            message: "Tem certeza que deseja marcar como lida as mensagens selecionadas?",
            //title: "Custom title",
            buttons: {
                success: {
                    label: "OK",
                    className: "btn-primary",
                    callback: function () {
                        marcarComoLidaSelecionadas();
                        $('#btnLidaSelecionadas').prop('disabled', false);
                    }
                },
                cancel: {
                    label: "Cancelar",
                    className: "btn-default",
                    callback: function () {
                        $('#btnLidaSelecionadas').prop('disabled', false);
                        return;
                    }
                }
            }
        });
    });



    $("#btnExcluirSelecionadas").on("click", function () {
        $('#btnExcluirSelecionadas').prop('disabled', true);

        checkboxes = $(".ckb:checked");

        if (checkboxes.length === 0) {
            bootbox.alert("Selecione ao menos uma notificação para excluir!");
            $('#btnExcluirSelecionadas').prop('disabled', false);
            return;
        }

        ids = [];

        $.each(checkboxes,
            function () {
                ids.push($(this).val());
            });

        bootbox.dialog({
            message: "Tem certeza que deseja remover as mensagens selecionadas?",
            //title: "Custom title",
            buttons: {
                success: {
                    label: "OK",
                    className: "btn-primary",
                    callback: function () {
                        excluirSelecionados();
                        $('#btnExcluirSelecionadas').prop('disabled', false);
                    }
                },
                cancel: {
                    label: "Cancelar",
                    className: "btn-default",
                    callback: function () {
                        $('#btnExcluirSelecionadas').prop('disabled', false);
                        return;
                    }
                }
            }
        });
    });

    function selecionarTodasNotificacoes(state, nome) {
        checkboxes = document.getElementsByName(nome);
        for (var i in checkboxes) {
            if (state) {
                $(checkboxes[i]).parent().addClass("active");
            } else {
                $(checkboxes[i]).parent().removeClass("active");
            }
            checkboxes[i].checked = state;
        }
    }
}