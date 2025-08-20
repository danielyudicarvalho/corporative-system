namespace Test.Logic.Builders.Reuniao.Votacao
{
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Reuniao.Votacao;

    internal class ReuniaoVotacaoItemBuilder
    {
        private int reuniaoVotacaoItemID;
        private int reuniaoVotacaoID;
        private int reuniaoItemID;
        private ESituacaoReuniaoVotacaoItem situacaoValorID;
        private ReuniaoVotacao votacao;
        private ReuniaoItem item;
        private readonly IList<ReuniaoDecisaoItem> decisoes = new List<ReuniaoDecisaoItem>();

        internal static ReuniaoVotacaoItemBuilder CriarUmNovoItemVotacao()
        {
            return new ReuniaoVotacaoItemBuilder();
        }

        internal ReuniaoVotacaoItemBuilder ComReuniaoVotacaoItemID(int reuniaoVotacaoItemID)
        {
            this.reuniaoVotacaoItemID = reuniaoVotacaoItemID;
            return this;
        }

        internal ReuniaoVotacaoItemBuilder ComReuniaoVotacaoID(int reuniaoVotacaoID)
        {
            this.reuniaoVotacaoID = reuniaoVotacaoID;
            return this;
        }

        internal ReuniaoVotacaoItemBuilder ComVotacao(ReuniaoVotacao votacao)
        {
            this.votacao = votacao;
            reuniaoVotacaoID = votacao.ReuniaoVotacaoID;
            return this;
        }

        internal ReuniaoVotacaoItemBuilder ComReuniaoItemID(int reuniaoItemID)
        {
            this.reuniaoItemID = reuniaoItemID;
            return this;
        }

        internal ReuniaoVotacaoItemBuilder ComItem(ReuniaoItem item)
        {
            this.item = item;
            reuniaoItemID = item.ReuniaoItemID;
            return this;
        }


        internal ReuniaoVotacaoItemBuilder AdicionarDecisao(ReuniaoDecisaoItem decisao)
        {
            decisoes.Add(decisao);
            return this;
        }

        internal ReuniaoVotacaoItemBuilder ComSituacao(ESituacaoReuniaoVotacaoItem situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal ReuniaoVotacaoItem Criar()
        {
            return new ReuniaoVotacaoItem
            {
                Item = item,
                ReuniaoItemID = reuniaoItemID,
                ReuniaoVotacaoID = reuniaoVotacaoID,
                ReuniaoVotacaoItemID = reuniaoVotacaoItemID,
                SituacaoValorID = situacaoValorID,
                Votacao = votacao,
                Decisoes = decisoes
            };
        }
    }
}