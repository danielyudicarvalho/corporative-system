namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using System;
    using System.Collections.Generic;

    internal class DividaAtivaMemoriaCalculoBuilder
    {
        private int _dividaAtivaMemoriaCalculoID;
        private decimal _valorOriginal;
        private decimal _valorAtualizado;
        private string _calculo;
        private int? _tipoCriterioCobrancaID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private readonly List<DividaAtivaMemoriaCalculoAcrescimo> _acrescimos = new List<DividaAtivaMemoriaCalculoAcrescimo>();

        internal static DividaAtivaMemoriaCalculoBuilder CriarUmaNovaDividaAtivaMemoriaCalculo()
        {
            return new DividaAtivaMemoriaCalculoBuilder();
        }

        internal DividaAtivaMemoriaCalculoBuilder ComDividaAtivaMemoriaCalculoID(int dividaAtivaMemoriaCalculoID)
        {
            _dividaAtivaMemoriaCalculoID = dividaAtivaMemoriaCalculoID;
            return this;
        }

        internal DividaAtivaMemoriaCalculoBuilder ComValorOriginal(decimal valorOriginal)
        {
            _valorOriginal = valorOriginal;
            return this;
        }

        internal DividaAtivaMemoriaCalculoBuilder ComValorAtualizado(decimal valorAtualizado)
        {
            _valorAtualizado = valorAtualizado;
            return this;
        }

        internal DividaAtivaMemoriaCalculoBuilder ComCalculo(string calculo)
        {
            _calculo = calculo;
            return this;
        }

        internal DividaAtivaMemoriaCalculoBuilder ComTipoCriterioCobrancaID(int tipoCriterioCobrancaID)
        {
            _tipoCriterioCobrancaID = tipoCriterioCobrancaID;
            return this;
        }

        internal DividaAtivaMemoriaCalculoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DividaAtivaMemoriaCalculoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DividaAtivaMemoriaCalculoBuilder AdicionarAcrescimo(DividaAtivaMemoriaCalculoAcrescimo acrescimo)
        {
            _acrescimos.Add(acrescimo);
            return this;
        }

        internal DividaAtivaMemoriaCalculo Criar()
        {
            return new DividaAtivaMemoriaCalculo
            {
                DividaAtivaMemoriaCalculoID = _dividaAtivaMemoriaCalculoID,
                ValorOriginal = _valorOriginal,
                ValorAtualizado = _valorAtualizado,
                Calculo = _calculo,
                TipoCriterioCobrancaID = _tipoCriterioCobrancaID,
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro,
                Acrescimos = _acrescimos
            };
        }
    }
}