namespace Test.Logic.Builders.Diaria.Solicitacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Diaria.Solicitacao;

    internal class DiariaSolicitacaoBloqueioBuilder
    {
        private int _diariaSolicitacaoBloqueioID;
        private int _diariaSolicitacaoID;
        private EMotivoBloqueioSolicitacaoDiaria _motivoBloqueioValorID;
        private ESituacaoDiariaSolicitacaoBloqueio _situacaoValorID;
        private DiariaSolicitacao _solicitacao;

        internal static DiariaSolicitacaoBloqueioBuilder CriarUmaNovaDiariaSolicitacaoBloqueio()
        {
            return new DiariaSolicitacaoBloqueioBuilder();
        }

        internal DiariaSolicitacaoBloqueioBuilder ComDiariaSolicitacaoBloqueioID(int diariaSolicitacaoBloqueioID)
        {
            _diariaSolicitacaoBloqueioID = diariaSolicitacaoBloqueioID;
            return this;
        }

        internal DiariaSolicitacaoBloqueioBuilder ComDiariaSolicitacaoID(int diariaSolicitacaoID)
        {
            _diariaSolicitacaoID = diariaSolicitacaoID;
            return this;
        }

        internal DiariaSolicitacaoBloqueioBuilder ComSolicitacao(DiariaSolicitacao solicitacao)
        {
            _solicitacao = solicitacao;
            _diariaSolicitacaoID = solicitacao.DiariaSolicitacaoID;
            return this;
        }

        internal DiariaSolicitacaoBloqueioBuilder ComMotivoBloqueio(EMotivoBloqueioSolicitacaoDiaria motivoBloqueioValorID)
        {
            _motivoBloqueioValorID = motivoBloqueioValorID;
            return this;
        }

        internal DiariaSolicitacaoBloqueioBuilder ComSituacao(ESituacaoDiariaSolicitacaoBloqueio situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaSolicitacaoBloqueio Criar()
        {
            return new DiariaSolicitacaoBloqueio
            {
                DiariaSolicitacaoBloqueioID = _diariaSolicitacaoBloqueioID,
                DiariaSolicitacaoID = _diariaSolicitacaoID,
                MotivoBloqueioValorID = _motivoBloqueioValorID,
                SituacaoValorID = _situacaoValorID,
                Solicitacao = _solicitacao
            };
        }
    }
}