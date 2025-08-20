namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using System.Linq;

    public partial class DiariaSolicitacao
    {
        public bool SituacaoPermiteCopia()
        {
            return !new[]
            {
                ESituacaoDiariaSolicitacao.CANCELADA,
                ESituacaoDiariaSolicitacao.PENDENTE

            }.Contains(SituacaoValorID);
        }

        internal void VerificaSePodeRealizarCopia()
        {
            if (!SituacaoPermiteCopia())
                AdicionarQuebraDeRegra($"Não é permitido copiar uma solicitação {SituacaoValorID.Descricao()}!");
        }

        internal DiariaSolicitacao Copiar(int usuarioID)
        {
            var solicitacao = Clone();
            solicitacao.DiariaSolicitacaoOrigemCopiaID = DiariaSolicitacaoID;
            solicitacao.SolicitacaoOrigemCopia = this;
            solicitacao.ConfigurarCamposParaInserirDadosBeneficiario(usuarioID);
            solicitacao.AdicionarHistorico(EAcaoDiariaSolicitacao.Passo_1________Dados_Beneficiário, null, usuarioID);
            solicitacao.GerarId();

            foreach (var roteiro in solicitacao.Roteiros)
                roteiro.ConfigurarCamposInsercao(usuarioID);

            return solicitacao;
        }

        internal DiariaSolicitacao Clone()
        {
            return new DiariaSolicitacao
            {
                PessoaFisicaID = PessoaFisicaID,
                PessoaFisica = PessoaFisica,
                Nome = Nome,
                TipoBeneficiarioValorID = TipoBeneficiarioValorID,
                TipoParticipacaoValorID = TipoParticipacaoValorID,
                DataInicioEvento = DataInicioEvento,
                DataFimEvento = DataFimEvento,
                ValorEventoPagoCrea = ValorEventoPagoCrea,
                ValorEvento = ValorEvento,
                AgendaReuniaoID = AgendaReuniaoID,
                Objetivo = Objetivo,
                Justificativa = Justificativa,
                DiariaAlcadaAprovacaoID = DiariaAlcadaAprovacaoID,
                OrdemAprovadorAtual = OrdemAprovadorAtual,
                DiariaAutorizadorID = DiariaAutorizadorID,
                Roteiros = RoteirosAtivos.Select(x => x.Clone()).ToList()
            };
        }
    }
}