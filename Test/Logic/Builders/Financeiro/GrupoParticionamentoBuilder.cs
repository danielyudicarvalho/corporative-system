namespace Test.Logic.Builders.Financeiro
{
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Financeiro;
    internal class GrupoParticionamentoBuilder
    {
        private int _grupoParticionamentoID;
        private string _nome;
        private ESituacao _situacaoValorID;
        private List<ItemGrupoParticionamento> _itens = new List<ItemGrupoParticionamento>();
        internal static GrupoParticionamentoBuilder CriarUmNovoGrupoParticionamento()
        {
            return new GrupoParticionamentoBuilder();
        }

        internal GrupoParticionamentoBuilder ComGrupoParticionamentoID(int grupoParticionamentoID)
        {
            _grupoParticionamentoID = grupoParticionamentoID;
            return this;
        }

        internal GrupoParticionamentoBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal GrupoParticionamentoBuilder ComGrupoParticionamentoID(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal GrupoParticionamentoBuilder AdicionarItemGrupoParticionamento(ItemGrupoParticionamento itemGrupoParticionamento)
        {
            _itens.Add(itemGrupoParticionamento);
            return this;
        }
        internal GrupoParticionamento Criar()
        {
            return new GrupoParticionamento
            {
                SituacaoValorID = _situacaoValorID,
                GrupoParticionamentoID = _grupoParticionamentoID,
                Nome = _nome,
                Itens = _itens
            };
        }
    }
}