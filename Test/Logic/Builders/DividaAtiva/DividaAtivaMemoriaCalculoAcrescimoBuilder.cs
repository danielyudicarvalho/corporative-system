namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using Domain.Logic.Entities.Financeiro;

    internal class DividaAtivaMemoriaCalculoAcrescimoBuilder
    {
        private int _dividaAtivaMemoriaCalculoAcrescimoID;
        private int _dividaAtivaMemoriaCalculoID;
        private decimal _valor;
        private int _acrescimoDecrescimoID;
        private AcrescimoDecrescimo _acrescimoDecrescimo;
        private DividaAtivaMemoriaCalculo _memoriaCalculo;

        internal static DividaAtivaMemoriaCalculoAcrescimoBuilder CriarUmaNovaDividaAtivaMemoriaCalculoAcrescimo()
        {
            return new DividaAtivaMemoriaCalculoAcrescimoBuilder();
        }

        internal DividaAtivaMemoriaCalculoAcrescimoBuilder ComDividaAtivaMemoriaCalculoAcrescimoID(int dividaAtivaMemoriaCalculoAcrescimoID)
        {
            _dividaAtivaMemoriaCalculoAcrescimoID = dividaAtivaMemoriaCalculoAcrescimoID;
            return this;
        }

        internal DividaAtivaMemoriaCalculoAcrescimoBuilder ComDividaAtivaMemoriaCalculoID(int dividaAtivaMemoriaCalculoID)
        {
            _dividaAtivaMemoriaCalculoID = dividaAtivaMemoriaCalculoID;
            return this;
        }

        internal DividaAtivaMemoriaCalculoAcrescimoBuilder ComDividaAtivaMemoriaCalculo(DividaAtivaMemoriaCalculo memoriaCalculo)
        {
            _memoriaCalculo = memoriaCalculo;
            _dividaAtivaMemoriaCalculoID = memoriaCalculo.DividaAtivaMemoriaCalculoID;
            return this;
        }

        internal DividaAtivaMemoriaCalculoAcrescimoBuilder ComAcrescimoDecrescimoID(int acrescimoDecrescimoID)
        {
            _acrescimoDecrescimoID = acrescimoDecrescimoID;
            return this;
        }

        internal DividaAtivaMemoriaCalculoAcrescimoBuilder ComAcrescimoDecrescimo(AcrescimoDecrescimo acrescimoDecrescimo)
        {
            _acrescimoDecrescimo = acrescimoDecrescimo;
            _acrescimoDecrescimoID = acrescimoDecrescimo.AcrescimoDecrescimoID;
            return this;
        }

        internal DividaAtivaMemoriaCalculoAcrescimoBuilder ComValor(decimal valor)
        {
            _valor = valor;
            return this;
        }

        internal DividaAtivaMemoriaCalculoAcrescimo Criar()
        {
            return new DividaAtivaMemoriaCalculoAcrescimo
            {
                AcrescimoDecrescimo = _acrescimoDecrescimo,
                AcrescimoDecrescimoID = _acrescimoDecrescimoID,
                DividaAtivaMemoriaCalculoAcrescimoID = _dividaAtivaMemoriaCalculoAcrescimoID,
                DividaAtivaMemoriaCalculoID = _dividaAtivaMemoriaCalculoID,
                MemoriaCalculo = _memoriaCalculo,
                Valor = _valor
            };
        }
    }
}