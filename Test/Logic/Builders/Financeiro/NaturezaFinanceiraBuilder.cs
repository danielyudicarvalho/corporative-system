namespace Test.Logic.Builders.Financeiro
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Financeiro;

    internal class NaturezaFinanceiraBuilder
    {
        private int _naturezaFinanceiraID;
        private string _descricao;
        private ENaturezaFinanceiraValor? _naturezaFinanceiraValorID;
        private int? _grupoParticionamentoID;
        private EContaFinanceira? _contaFinanceiraValorID;
        private int _debitoPlanoContasContabilID;
        private int _creditoPlanoContasContabilID;
        private int? _debitoPlanoContasContabilOrcamentarioID;
        private int? _creditoPlanoContasContabilOrcamentarioID;
        private ESituacao _situacaoValorID;
        private GrupoParticionamento _grupoParticionamento;
        private PlanoContasContabil _debitoPlanoContasContabil;
        private PlanoContasContabil _creditoPlanoContasContabil;
        private PlanoContasContabil _debitoPlanoContasContabilOrcamentario;
        private PlanoContasContabil _creditoPlanoContasContabilOrcamentario;

        internal static NaturezaFinanceiraBuilder CriarUmaNovaNaturezaFinanceira()
        {
            return new NaturezaFinanceiraBuilder();
        }

        internal NaturezaFinanceiraBuilder ComNaturezaFinanceiraID(int naturezaFinanceiraID)
        {
            _naturezaFinanceiraID = naturezaFinanceiraID;
            return this;
        }

        internal NaturezaFinanceiraBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal NaturezaFinanceiraBuilder ComNaturezaFinanceira(ENaturezaFinanceiraValor naturezaFinanceiraValorID)
        {
            _naturezaFinanceiraValorID = naturezaFinanceiraValorID;
            return this;
        }

        internal NaturezaFinanceiraBuilder ComGrupoParticionamentoID(int grupoParticionamentoID)
        {
            _grupoParticionamentoID = grupoParticionamentoID;
            return this;
        }

        internal NaturezaFinanceiraBuilder ComGrupoParticionamento(GrupoParticionamento grupoParticionamento)
        {
            _grupoParticionamento = grupoParticionamento;
            _grupoParticionamentoID = grupoParticionamento.GrupoParticionamentoID;
            return this;
        }

        internal NaturezaFinanceiraBuilder ComContaFinanceira(EContaFinanceira contaFinanceiraValorID)
        {
            _contaFinanceiraValorID = contaFinanceiraValorID;
            return this;
        }

        internal NaturezaFinanceiraBuilder ComDebitoPlanoContasContabilID(int debitoPlanoContasContabilID)
        {
            _debitoPlanoContasContabilID = debitoPlanoContasContabilID;
            return this;
        }

        internal NaturezaFinanceiraBuilder ComDebitoPlanoContasContabil(PlanoContasContabil debitoPlanoContasContabil)
        {
            _debitoPlanoContasContabil = debitoPlanoContasContabil;
            _debitoPlanoContasContabilID = debitoPlanoContasContabil.PlanoContasContabilID;
            return this;
        }

        internal NaturezaFinanceiraBuilder ComCreditoPlanoContasContabilID(int creditoPlanoContasContabilID)
        {
            _creditoPlanoContasContabilID = creditoPlanoContasContabilID;
            return this;
        }

        internal NaturezaFinanceiraBuilder ComCreditoPlanoContasContabil(PlanoContasContabil creditoPlanoContasContabil)
        {
            _creditoPlanoContasContabil = creditoPlanoContasContabil;
            _creditoPlanoContasContabilID = creditoPlanoContasContabil.PlanoContasContabilID;
            return this;
        }

        internal NaturezaFinanceiraBuilder ComDebitoPlanoContasContabilOrcamentarioID(int debitoPlanoContasContabilOrcamentarioID)
        {
            _debitoPlanoContasContabilOrcamentarioID = debitoPlanoContasContabilOrcamentarioID;
            return this;
        }

        internal NaturezaFinanceiraBuilder ComDebitoPlanoContasContabilOrcamentario(PlanoContasContabil debitoPlanoContasContabilOrcamentario)
        {
            _debitoPlanoContasContabilOrcamentario = debitoPlanoContasContabilOrcamentario;
            _debitoPlanoContasContabilOrcamentarioID = debitoPlanoContasContabilOrcamentario.PlanoContasContabilID;
            return this;
        }

        internal NaturezaFinanceiraBuilder ComCreditoPlanoContasContabilOrcamentarioID(int creditoPlanoContasContabilOrcamentarioID)
        {
            _creditoPlanoContasContabilOrcamentarioID = creditoPlanoContasContabilOrcamentarioID;
            return this;
        }

        internal NaturezaFinanceiraBuilder ComCreditoPlanoContasContabilOrcamentario(PlanoContasContabil creditoPlanoContasContabilOrcamentario)
        {
            _creditoPlanoContasContabilOrcamentario = creditoPlanoContasContabilOrcamentario;
            _creditoPlanoContasContabilOrcamentarioID = creditoPlanoContasContabilOrcamentario.PlanoContasContabilID;
            return this;
        }

        internal NaturezaFinanceiraBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal NaturezaFinanceira Criar()
        {
            return new NaturezaFinanceira
            {
                ContaFinanceiraValorID = _contaFinanceiraValorID,
                CreditoPlanoContasContabil = _creditoPlanoContasContabil,
                CreditoPlanoContasContabilID = _creditoPlanoContasContabilID,
                CreditoPlanoContasContabilOrcamentario = _creditoPlanoContasContabilOrcamentario,
                CreditoPlanoContasContabilOrcamentarioID = _creditoPlanoContasContabilOrcamentarioID,
                DebitoPlanoContasContabil = _debitoPlanoContasContabil,
                DebitoPlanoContasContabilID = _debitoPlanoContasContabilID,
                DebitoPlanoContasContabilOrcamentario = _debitoPlanoContasContabilOrcamentario,
                DebitoPlanoContasContabilOrcamentarioID = _debitoPlanoContasContabilOrcamentarioID,
                Descricao = _descricao,
                GrupoParticionamento = _grupoParticionamento,
                GrupoParticionamentoID = _grupoParticionamentoID,
                NaturezaFinanceiraID = _naturezaFinanceiraID,
                NaturezaFinanceiraValorID = _naturezaFinanceiraValorID,
                SituacaoValorID = _situacaoValorID
            };
        }
    }
}