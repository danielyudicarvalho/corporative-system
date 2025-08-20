namespace Domain.Logic.Entities.Diaria.Cotacao
{
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using System.Linq;

    public partial class DiariaCotacao
    {
        public bool PodeAlterarSituacao()
        {
            return ObterSituacoesQuePermitemAlterar().Contains(SituacaoValorID);
        }

        internal void AlterarSituacao(DiariaCotacao cotacao, int usuarioID)
        {
            VerificaSeEstaComSituacao(ObterSituacoesQuePermitemAlterar());
            if (!EhValido) return;

            DiariaMotivoID = cotacao.DiariaMotivoID;
            Justificativa = cotacao.Justificativa;

            AtualizarSituacaoGerandoHistorico(cotacao.SituacaoValorID, EAcaoDiariaCotacao.Situação_Alterada, usuarioID);
            if (!EhValido) return;

            InformarEticketEPassagem(cotacao, usuarioID);
            if (!EhValido) return;

            ValidarAlterarSituacao();
        }

        private ESituacaoDiariaCotacao[] ObterSituacoesQuePermitemAlterar()
        {
            return new[] {  ESituacaoDiariaCotacao.RESERVAR_PASSAGEM, ESituacaoDiariaCotacao.PASSAGEM_RESERVADA, ESituacaoDiariaCotacao.PASSAGEM_ANALISADA, ESituacaoDiariaCotacao.AUTORIZADA, ESituacaoDiariaCotacao.AGUARDANDO_SELECIONAR_PASSAGEM };
        }
        private void InformarEticketEPassagem(DiariaCotacao cotacao, int usuarioID)
        {
            if (SituacaoValorID != ESituacaoDiariaCotacao.PASSAGEM_EMITIDA) return;

            foreach (var passagem in PassagensAtivas)
            {
                passagem.InformarEticketEPassagem(cotacao.Passagens.FirstOrDefault(x => x.DiariaCotacaoPassagemID == passagem.DiariaCotacaoPassagemID), usuarioID);
                if (passagem.EhValido) continue;

                AdicionarQuebrasDeRegra(passagem.ObterMensagens());
            }
        }
        private void ValidarAlterarSituacao()
        {
            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a situação!");

            ValidarPassagemEmitida();

            if (!new[] { ESituacaoDiariaCotacao.AGUARDANDO_AUTORIZAÇÃO, ESituacaoDiariaCotacao.COTAÇÃO_ENCERRADA, ESituacaoDiariaCotacao.CORREÇÃO_DO_PEDIDO_DE_DIÁRIA }.Contains(SituacaoValorID)) return;

            if (!DiariaMotivoID.HasValue || DiariaMotivoID < 0)
                AdicionarQuebraDeRegra("Informe o motivo!");

            if (string.IsNullOrEmpty(Justificativa))
                AdicionarQuebraDeRegra("Informe a justificativa!");
        }
        private void ValidarPassagemEmitida()
        {
            if (SituacaoValorID != ESituacaoDiariaCotacao.PASSAGEM_EMITIDA) return;

            if (!PassagensAtivas.Any())
                AdicionarQuebraDeRegra("Informe as passagens!");

            if (PassagensAtivas.Any(x =>  string.IsNullOrWhiteSpace(x.CodigoReserva) && x.Roteiro.MeioTransporteValorID == EMeioTransporte.Aéreo))
                AdicionarQuebraDeRegra("Obrigatório informar todos E-tickets!");

            if (PassagensAtivas.Any(x => x.SumarioAnexoID == null))
                AdicionarQuebraDeRegra("Obrigatório informar todas as passagens!");
        }
    }
}