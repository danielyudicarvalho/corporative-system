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

    $(function () {
        $("#ValorPago").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 14, centsLimit: 2, thousandsSeparator: "", centsSeparator: "," });
    });

    $(document).on("click", ".btnBaixar", function () {

        limparAlertDismissible();
        $("#frmBaixarAnuidade").each(function () { this.reset(); });

        var data = JSON.parse(this.name);
        $("#TituloID").val(data.TituloID);
        $("#ProfissionalSistemaID").val(data.ProfissionalSistemaID);
        $("#NumeroParcela").val(data.NumeroParcela);
        $("#nParcela").text(data.NumeroParcela);
        $("#Exercicio").text(data.Exercicio);
        $("#baixa-manual-modal").modal("show");
    });
    $(document).on("click", "#btnAtualizarRnp", function () {
        $.get(contentRoot + "ProfissionalSistema/AtualizarRNP", { id: $("#PessoaID").val(), cpf: $("#CpfCnpj").val() }).success(function (data) {
            bootbox.dialog({
                message: data.mensagem,
                buttons: {
                    success: {
                        label: "OK",
                        className: "btn-primary",
                        callback: function () {
                            if (data.situacao) {
                                location.reload();
                            }
                        }
                    }
                }
            });
        });
    });
    $(document).on("click", "#btnCancelarAnotacaoCurso", function () {
        if ($(this).hasClass("disabled")) return;

        var mensagemConfirmacao = $(this).data("mensagemconfirmacao");
        var btnSubmit = $("#" + $(this).data("idbtnsubmit"));

        bootbox.confirm(mensagemConfirmacao, function (result) {
            if (result) btnSubmit.click();
        });
    });
}(window.jQuery, window, document));

function finalizarBaixa() {
    $("#frmBaixarAnuidade").each(function () {
        this.reset();
    });

    finalizarRequisicaoAjax();
    $("#baixa-manual-modal").modal("hide");
}