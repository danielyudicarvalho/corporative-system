namespace Domain.Logic.Entities.Reuniao.Convocacao
{
    using ConstantTypes;
    using System.Collections.Generic;

    public partial class ReuniaoConvocacao
    {
        public bool PodeAlterar()
        {
            return Pauta?.SituacaoValorID == ESituacaoReuniaoPauta.ATIVA
                && (Pauta?.ReuniaoValida == null || Pauta.ReuniaoValida.SituacaoValorID == ESituacaoReuniao.CANCELADA)
                && SituacaoValorID == ESituacaoReuniaoConvocacao.ATIVA;
        }

        internal void VerificaSePodeSerAlterada()
        {
            if (PodeAlterar()) return;

            AdicionarQuebraDeRegraEnviarOuAlterar();
        }

        internal void Alterar(string texto, List<ReuniaoConvocado> listaConvocados, int usuarioID)
        {
            VerificaSePodeSerAlterada();
            if (!EhValido) return;

            var convocacao = new ReuniaoConvocacao(texto, listaConvocados, usuarioID) { Pauta = Pauta };
            if (!convocacao.EstadoValido())
            {
                AdicionarQuebrasDeRegra(convocacao.ObterMensagens());
                return;
            }

            AtribuirSituacao(ESituacaoReuniaoConvocacao.SUBSTITUÍDA, usuarioID);
            convocacao.ConvocacaoSubstituida = this;
            convocacao.ReuniaoConvocacaoSubstituidaID = ReuniaoConvocacaoID;
            Pauta.ConvocacaoValida = convocacao;
        }

        private void AdicionarQuebraDeRegraEnviarOuAlterar()
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoConvocacao.ATIVA);
            if (!EhValido) return;

            Pauta.VerificaSeEstaComSituacao(ESituacaoReuniaoPauta.ATIVA);
            Pauta.VerificaSePossuiReuniaoValidaDiferenteDeCancelada();
            if (Pauta.EhValido) return;

            AdicionarQuebrasDeRegra(Pauta.ObterMensagens());
        }
    }
}