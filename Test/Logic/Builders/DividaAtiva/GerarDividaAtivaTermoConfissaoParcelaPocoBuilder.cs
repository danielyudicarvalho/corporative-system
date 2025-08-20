namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.Entities.Financeiro.Boleto;
    using Domain.Logic.Entities.Galera.Financeiro;
    using Domain.Logic.Entities.Poco.DividaAtiva;

    internal class GerarDividaAtivaTermoConfissaoParcelaPocoBuilder
    {
        internal int _numeroParcela;
        internal string _nossoNumeroParcela;
        internal Boleto _boleto;
        internal BoletoGaleraPoco _boletoSistemaLegado;

        internal static GerarDividaAtivaTermoConfissaoParcelaPocoBuilder CriarUmaNovaGerarDividaAtivaTermoConfissaoParcelaPoco()
        {
            return new GerarDividaAtivaTermoConfissaoParcelaPocoBuilder();
        }

        internal GerarDividaAtivaTermoConfissaoParcelaPocoBuilder ComNumero(int numero)
        {
            _numeroParcela = numero;
            return this;
        }

        internal GerarDividaAtivaTermoConfissaoParcelaPocoBuilder ComNossoNumero(string nossoNumeroParcela)
        {
            _nossoNumeroParcela = nossoNumeroParcela;
            return this;
        }

        internal GerarDividaAtivaTermoConfissaoParcelaPocoBuilder ComBoleto(Boleto boleto)
        {
            _boleto = boleto;
            return this;
        }

        internal GerarDividaAtivaTermoConfissaoParcelaPocoBuilder ComBoletoSistemaLegado(BoletoGaleraPoco boletoSistemaLegado)
        {
            _boletoSistemaLegado = boletoSistemaLegado;
            return this;
        }

        internal GerarDividaAtivaTermoConfissaoParcelaPoco Criar()
        {
            return new GerarDividaAtivaTermoConfissaoParcelaPoco
            {
                NossoNumeroParcela = _nossoNumeroParcela,
                NumeroParcela = _numeroParcela,
                Boleto = _boleto,
                BoletoSistemaLegado = _boletoSistemaLegado
            };
        }
    }
}