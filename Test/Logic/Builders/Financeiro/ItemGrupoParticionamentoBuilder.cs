namespace Test.Logic.Builders.Financeiro
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Financeiro;

    public class ItemGrupoParticionamentoBuilder
    {
        private int _itemGrupoParticionamentoID;
        private int _grupoParticionamentoID;
        private int _pessoaJuridicaID;
        private decimal _porcentagem;
        private ESituacao _situacaoValorID;
        private GrupoParticionamento _grupoParticionamento;
        private PessoaJuridica _pessoaJuridica;

        internal static ItemGrupoParticionamentoBuilder CriarUmNovoItemGrupoParticionamento()
        {
            return new ItemGrupoParticionamentoBuilder();
        }

        internal ItemGrupoParticionamentoBuilder ComItemGrupoParticionamentoID(int itemGrupoParticionamentoID)
        {
            _itemGrupoParticionamentoID = itemGrupoParticionamentoID;
            return this;
        }

        internal ItemGrupoParticionamentoBuilder ComGrupoParticionamentoID(int grupoParticionamentoID)
        {
            _grupoParticionamentoID = grupoParticionamentoID;
            return this;
        }

        internal ItemGrupoParticionamentoBuilder ComGrupoParticionamento(GrupoParticionamento grupoParticionamento)
        {
            _grupoParticionamento = grupoParticionamento;
            _grupoParticionamentoID = grupoParticionamento.GrupoParticionamentoID;
            return this;
        }

        internal ItemGrupoParticionamentoBuilder ComPessoaJuridicaID(int pessoaJuridicaID)
        {
            _pessoaJuridicaID = pessoaJuridicaID;
            return this;
        }

        internal ItemGrupoParticionamentoBuilder ComPessoaJuridica(PessoaJuridica pessoaJuridica)
        {
            _pessoaJuridica = pessoaJuridica;
            _pessoaJuridicaID = pessoaJuridica.PessoaID;
            return this;
        }

        internal ItemGrupoParticionamentoBuilder ComPorcentagem(decimal porcentagem)
        {
            _porcentagem = porcentagem;
            return this;
        }

        internal ItemGrupoParticionamentoBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ItemGrupoParticionamento Criar()
        {
            return new ItemGrupoParticionamento
            {
                SituacaoValorID = _situacaoValorID,
                GrupoParticionamentoID = _grupoParticionamentoID,
                GrupoParticionamento = _grupoParticionamento,
                ItemGrupoParticionamentoID = _itemGrupoParticionamentoID,
                PessoaJuridica = _pessoaJuridica,
                PessoaJuridicaID = _pessoaJuridicaID,
                Porcentagem = _porcentagem
            };
        }
    }
}