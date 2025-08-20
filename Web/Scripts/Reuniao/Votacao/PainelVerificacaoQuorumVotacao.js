(function ($, window, document) {
    var acompanharVotacaoReuniaoHub;

    $(function () {
        $("nav, footer, #divContakoWidgetJSIntegrado").remove();
        acompanharVotacaoReuniaoHub = $.connection.acompanharVotacaoReuniaoHub;

        acompanharVotacaoReuniaoHub.client.votacaoEncerrada = function (codigoReuniao) {
            if (codigoReuniao !== $("#Codigo").val()) return;

            $("#status").empty().load(window.contentRoot + "Reuniao/PainelVotacaoEncerrada", { id: codigoReuniao }, function () { });
        }
        acompanharVotacaoReuniaoHub.client.votacaoParticipanteRealizada = function (codigoParticipante) {
            $("[data-labelvotacaoparticipante='" + codigoParticipante + "']").text("Votou");
            $("[data-labelvotacaoparticipante='" + codigoParticipante + "']").removeClass("label-danger");
            $("[data-labelvotacaoparticipante='" + codigoParticipante + "']").addClass("label-success");
        }
        acompanharVotacaoReuniaoHub.client.votacaoParticipantePresidenteRealizada = function (codigoParticipante, votoValorID, descricaoOpcaoVotada) {
            $("[data-labelvotacaoparticipantepresidente='" + codigoParticipante + "']").removeClass("label-warning");

            if (verificaValor(votoValorID)) {
                $("[data-labelvotacaoparticipantepresidente='" + codigoParticipante + "']").text(votoValorID === 1026 ? "Favorável" : "Contrário");
                $("[data-labelvotacaoparticipantepresidente='" + codigoParticipante + "']").addClass(votoValorID === 1026 ? "label-success" : "label-danger");
            }
            else {
                $("[data-labelvotacaoparticipantepresidente='" + codigoParticipante + "']").text(descricaoOpcaoVotada);
                $("[data-labelvotacaoparticipantepresidente='" + codigoParticipante + "']").addClass("label-success");
            }
        }
        acompanharVotacaoReuniaoHub.client.presencaParticipanteRealizada = function (codigoReuniao, codigoParticipante) {
            if (codigoReuniao !== $("#Codigo").val()) return;

            $("[data-labelpresencaparticipante='" + codigoParticipante + "']").text("Presente");
            $("[data-labelpresencaparticipante='" + codigoParticipante + "']").removeClass("label-danger");
            $("[data-labelpresencaparticipante='" + codigoParticipante + "']").addClass("label-success");

            var totalPresentes = Number($("#spantotapresente").data("total")) + 1;
            var totalAguardandoPresenca = Number($("#spantotalaguardandopresenca").data("total")) - 1;

            $("#spantotapresente").text(totalPresentes);
            $("#spantotalaguardandopresenca").text(totalAguardandoPresenca);
            $("#spantotapresente").data("total", totalPresentes);
            $("#spantotalaguardandopresenca").data("total", totalAguardandoPresenca);
        }
        acompanharVotacaoReuniaoHub.client.iniciarVerificacaoQuorumOuVotacao = function (codigoReuniao) {
            if (codigoReuniao !== $("#Codigo").val()) return;

            window.location.reload(true);
        }

        $.connection.hub.start();
        $.connection.hub.disconnected(function () { setTimeout(function () { $.connection.hub.start(); }, 1000); });
        setTimeout(function () { window.location.reload(true); }, 60000);
    });
}(window.jQuery, window, document));