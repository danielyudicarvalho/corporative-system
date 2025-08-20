namespace Domain.Logic.Entities.Reuniao.Convocacao
{
    using Commons.Util;
    using ConstantTypes;
    using System;
    using System.Linq;
    using static System.DateTime;

    public partial class ReuniaoConvocacao
    {
        public bool PodeEnviar()
        {
            return Pauta?.SituacaoValorID == ESituacaoReuniaoPauta.ATIVA
                && (Pauta?.ReuniaoValida == null || Pauta.ReuniaoValida.SituacaoValorID == ESituacaoReuniao.CANCELADA)
                && SituacaoValorID == ESituacaoReuniaoConvocacao.ATIVA
                && !DataEnvio.HasValue && ConvocadosAtivos.Any();
        }

        internal string ObterAssuntoParaEnvioConvocacao()
        {
            return Pauta.ObterAssunto();
            
        }

        internal string ObterTextoParaTituloNotificacaoEnvioConvocacao()
        {
            return $"Convocação {Pauta.ObterAssunto()}";
        }

        internal void Enviar(int usuarioID)
        {
            VerificaSePodeEnviar();
            if (!EhValido) return;

            DataEnvio = Now;
            UsuarioEnvioID = usuarioID;
            ConvocadosAtivos.ToList().ForEach(convocado => convocado.EnviarConvocacao(usuarioID));
        }

        internal ReuniaoConvocado ObterConvocadoParaReenviarConvocacao(Guid id)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoConvocacao.ATIVA);
            if (!EhValido) return null;

            if (!DataEnvio.HasValue)
            {
                AdicionarQuebraDeRegra("A convocação não foi enviada!");
                return null;
            }

            Pauta.VerificaSeEstaComSituacao(ESituacaoReuniaoPauta.ATIVA);
            Pauta.VerificaSePossuiReuniaoValidaDiferenteDeCancelada();
            if (!Pauta.EhValido)
            {
                AdicionarQuebrasDeRegra(Pauta.ObterMensagens());
                return null;
            }

            var convocado = ObterConvocadoPorId(id);
            if (convocado == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter o convocado!");
                return null;
            }

            convocado.VerificaSeEstaComSituacao(ESituacaoReuniaoConvocado.ATIVO);
            if (convocado.EhValido) return convocado;

            AdicionarQuebrasDeRegra(convocado.ObterMensagens());
            return null;
        }

        internal void Reenviar(Guid id, string email,string texto, int usuarioID)
        {
            var convocado = ObterConvocadoParaReenviarConvocacao(id);
            if (!EhValido) return;

            convocado.ReenviarConvocacao(email,texto, usuarioID);
            if (convocado.EhValido) return;

            AdicionarQuebrasDeRegra(convocado.ObterMensagens());
        }

        private void VerificaSePodeEnviar()
        {
            if (PodeEnviar()) return;

            AdicionarQuebraDeRegraEnviarOuAlterar();
            if (!EhValido) return;

            if (!ConvocadosAtivos.Any())
            {
                AdicionarQuebraDeRegra("A convocação não possui convocados ativos!");
                return;
            }

            AdicionarQuebraDeRegra("A convocação já foi enviada!");
        }
    }
}