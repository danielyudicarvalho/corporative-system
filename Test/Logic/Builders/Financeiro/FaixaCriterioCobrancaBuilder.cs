namespace Test.Logic.Builders.Financeiro
{
    using Domain.Logic.Entities.Financeiro;

    internal class FaixaCriterioCobrancaBuilder
    {
        private int _faixaCriterioCobrancaID;
        private int _criterioCobrancaID;
        private int? _naturezaFinanceiraID;
        private decimal _inicio;
        private decimal? _fim;
        private decimal _valor;
        private CriterioCobranca _criterioCobranca;
        private NaturezaFinanceira _naturezaFinanceira;

        internal static FaixaCriterioCobrancaBuilder CriarUmaNovaFaixaDeCriterio()
        {
            return new FaixaCriterioCobrancaBuilder();
        }

        internal FaixaCriterioCobrancaBuilder ComFaixaCriterioCobrancaID(int faixaCriterioCobrancaID)
        {
            _faixaCriterioCobrancaID = faixaCriterioCobrancaID;
            return this;
        }

        internal FaixaCriterioCobrancaBuilder ComInicio(double inicio)
        {
            _inicio = (decimal)inicio;
            return this;
        }

        internal FaixaCriterioCobrancaBuilder ComFim(double fim)
        {
            _fim = (decimal)fim;
            return this;
        }

        internal FaixaCriterioCobrancaBuilder ComValor(decimal valor)
        {
            _valor = valor;
            return this;
        }

        internal FaixaCriterioCobrancaBuilder ComCriterioCobranca(CriterioCobranca criterioCobranca)
        {
            _criterioCobrancaID = criterioCobranca.CriterioCobrancaID;
            _criterioCobranca = criterioCobranca;
            return this;
        }

        internal FaixaCriterioCobrancaBuilder ComNaturezaFinanceira(NaturezaFinanceira naturezaFinanceira)
        {
            _naturezaFinanceiraID = naturezaFinanceira.NaturezaFinanceiraID;
            _naturezaFinanceira = naturezaFinanceira;
            return this;
        }

        internal FaixaCriterioCobranca Criar()
        {
            return new FaixaCriterioCobranca
            {
                FaixaCriterioCobrancaID = _faixaCriterioCobrancaID,
                CriterioCobrancaID = _criterioCobrancaID,
                NaturezaFinanceiraID = _naturezaFinanceiraID,
                Inicio = _inicio,
                Fim = _fim,
                Valor = _valor,
                CriterioCobranca = _criterioCobranca ?? new CriterioCobranca(),
                NaturezaFinanceira = _naturezaFinanceira ?? new NaturezaFinanceira()
            };
        }
    }
}