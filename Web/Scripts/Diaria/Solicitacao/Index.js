(function ($, window, document) {
    $(function () {
        $("#NumeroProtocolo").mask("9999/999999-9");
        $("#CPFBeneficiario").mask("999.999.999-99");
        $("#TodosDocumentosForamAssinados").bootstrapSwitch();
        $("#PossuiDocumentoPendenteDeAssinatura").bootstrapSwitch();
        $("#PossuiBloqueioAtivo").bootstrapSwitch();
    });

    $(document).on("click", ".copiar", function (e) {
        var link = $(this).attr("href");
        e.preventDefault();
        bootbox.dialog({
            message: $(this).data("mensagem"),
            //title: "Custom title",
            buttons: {
                success: {
                    label: "OK",
                    className: "btn-primary",
                    callback: function () {
                        document.location.href = link;
                    }
                },
                cancel: {
                    label: "Cancelar",
                    className: "btn-default",
                    callback: function () {
                        return;
                    }
                }
            }
        });
    });
    $("#TipoParticipacaoValorID").on("change", function () {
        //Evento 835
        //Serviços de interesse do sistema CONFEA/CREA 836

        var agendaReuniaoSelect = $("#AgendaReuniaoID");
        var bloquear = Number(this.value) === 835 || Number(this.value) === 836 || !verificaValor(this.value);

        agendaReuniaoSelect.select2("val", bloquear ? "" : agendaReuniaoSelect.select2("val"));
        agendaReuniaoSelect.prop("disabled", bloquear);
    });
}(window.jQuery, window, document));