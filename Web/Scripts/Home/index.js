document.addEventListener("DOMContentLoaded", function () {
    var exibirPopup = '@ViewBag.ExibirPopupAnuidade'.toLowerCase() === 'true';

    if (exibirPopup) {
        bootbox.dialog({
            title: "?? Notificação de Inadimplência",
            message: `
                <p>Identificamos uma <strong>inadimplência em seu registro profissional</strong> junto ao <strong>Crea-MS</strong>.</p>

                <p>Para regularizar sua situação, acesse:<br>
                ?? <a href="/Anuidade/Visualizar" target="_blank">clique aqui</a></p>

                <hr>

                <p>?? <strong>Atendimento via WhatsApp:</strong><br>
                (67) 3368-1000<br>
                ?? Segunda a sexta-feira, das 12h às 18h</p>

                <hr>

                <p>?? <strong>Já regularizou em outro Regional?</strong><br>
                Envie o comprovante de pagamento para:<br>
                ?? <a href="mailto:atendimento@creams.org.br">atendimento@creams.org.br</a></p>
            `,
            buttons: {
                confirm: {
                    label: "Visualizar anuidade",
                    className: "btn-primary",
                    callback: function () {
                        window.open("/Anuidade/Visualizar", "_blank");
                    }
                },
                cancel: {
                    label: "Fechar",
                    className: "btn-secondary"
                }
            },
            backdrop: true
        });
    }
});       