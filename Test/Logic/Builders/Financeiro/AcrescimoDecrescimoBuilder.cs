namespace Test.Logic.Builders.Financeiro
{
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Financeiro;
    using System;

    internal class AcrescimoDecrescimoBuilder
    {
        private int _acrescimoDecrescimoID;
        private int _criterioCobrancaID;
        private EAcrescimoDecrescimo _acrescimoDecrescimoValorID;
        private DateTime _dataInicio;
        private DateTime _dataFim;
        private int? _naturezaFinanceiraID;
        private decimal _porcentagem;
        private int _criterioID;
        private NaturezaFinanceira _naturezaFinanceira;
        private CriterioCobranca _criterioCobranca;
        private CriterioCobranca _criterio;

        internal static AcrescimoDecrescimoBuilder CriarUmNovoAcrescimoDecrescimo()
        {
            return new AcrescimoDecrescimoBuilder();
        }

        internal AcrescimoDecrescimoBuilder ComAcrescimoDecrescimoID(int acrescimoDecrescimoID)
        {
            _acrescimoDecrescimoID = acrescimoDecrescimoID;
            return this;
        }

        internal AcrescimoDecrescimoBuilder ComCriterioCobrancaID(int criterioCobrancaID)
        {
            _criterioCobrancaID = criterioCobrancaID;
            return this;
        }

        internal AcrescimoDecrescimoBuilder ComCriterioCobranca(CriterioCobranca criterioCobranca)
        {
            _criterioCobranca = criterioCobranca;
            _criterioCobrancaID = criterioCobranca.CriterioCobrancaID;
            return this;
        }

        internal AcrescimoDecrescimoBuilder ComCriterioID(int criterioID)
        {
            _criterioID = criterioID;
            return this;
        }

        internal AcrescimoDecrescimoBuilder ComCriterio(CriterioCobranca criterio)
        {
            _criterio = criterio;
            _criterioID = criterio.CriterioCobrancaID;
            return this;
        }

        internal AcrescimoDecrescimoBuilder ComAcrescimoDecrescimo(EAcrescimoDecrescimo acrescimoDecrescimoValorID)
        {
            _acrescimoDecrescimoValorID = acrescimoDecrescimoValorID;
            return this;
        }

        internal AcrescimoDecrescimoBuilder ComDataInicio(DateTime dataInicio)
        {
            _dataInicio = dataInicio;
            return this;
        }

        internal AcrescimoDecrescimoBuilder ComDataFim(DateTime dataFim)
        {
            _dataFim = dataFim;
            return this;
        }

        internal AcrescimoDecrescimoBuilder ComNaturezaFinanceiraID(int naturezaFinanceiraID)
        {
            _naturezaFinanceiraID = naturezaFinanceiraID;
            return this;
        }

        internal AcrescimoDecrescimoBuilder ComNaturezaFinanceira(NaturezaFinanceira naturezaFinanceira)
        {
            _naturezaFinanceira = naturezaFinanceira;
            _naturezaFinanceiraID = naturezaFinanceira.NaturezaFinanceiraID;
            return this;
        }

        internal AcrescimoDecrescimoBuilder ComNaturezaFinanceiraMulta()
        {
            _naturezaFinanceiraID = 1;
            _naturezaFinanceira = new NaturezaFinanceira
            {
                NaturezaFinanceiraID = 1,
                DebitoPlanoContasContabilID = 1,
                CreditoPlanoContasContabilID = 1,
                DebitoPlanoContasContabilOrcamentarioID = 1,
                CreditoPlanoContasContabilOrcamentarioID = 1
            };
            return this;
        }

        internal AcrescimoDecrescimoBuilder ComPorcentagem(decimal porcentagem)
        {
            _porcentagem = porcentagem;
            return this;
        }

        internal AcrescimoDecrescimo Criar()
        {
            return new AcrescimoDecrescimo
            {
                Criterio = _criterio,
                CriterioCobranca = _criterioCobranca,
                CriterioCobrancaID = _criterioCobrancaID,
                AcrescimoDecrescimoID = _acrescimoDecrescimoID,
                AcrescimoDecrescimoValorID = _acrescimoDecrescimoValorID,
                CriterioID = _criterioID,
                DataFim = _dataFim,
                DataInicio = _dataInicio,
                NaturezaFinanceira = _naturezaFinanceira,
                NaturezaFinanceiraID = _naturezaFinanceiraID,
                Porcentagem = _porcentagem
            };
        }
    }
}