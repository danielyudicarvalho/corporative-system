namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Financeiro.Boleto;
    using System;
    using System.Collections.Generic;

    internal class DividaAtivaTermoConfissaoParcelaBuilder
    {
        private int _dividaAtivaTermoConfissaoParcelaID;
        private int _dividaAtivaTermoConfissaoID;
        private int _numero;
        private int? _boletoID;
        private string _nossoNumero;
        private decimal _valor;
        private decimal? _valorPago;
        private DateTime _dataVencimento;
        private DateTime? _dataPagamento;
        private DateTime? _dataBaixaManual;
        private DateTime? _dataValidadeBaixaManual;
        private int? _usuarioBaixaManualID;
        private ESituacaoBoleto? _situacaoBaixaValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private ESituacaoDividaAtivaTermoConfissaoParcela _situacaoValorID;
        private DividaAtivaTermoConfissao _dividaAtivaTermoConfissao;
        private Boleto _boleto;
        private readonly IList<Guia> guias = new List<Guia>();

        internal static DividaAtivaTermoConfissaoParcelaBuilder CriarUmaNovaDividaAtivaTermoConfissaoParcela()
        {
            return new DividaAtivaTermoConfissaoParcelaBuilder();
        }

        internal DividaAtivaTermoConfissaoParcelaBuilder ComDividaAtivaTermoConfissaoParcelaID(int dividaAtivaTermoConfissaoParcelaID)
        {
            _dividaAtivaTermoConfissaoParcelaID = dividaAtivaTermoConfissaoParcelaID;
            return this;
        }

        internal DividaAtivaTermoConfissaoParcelaBuilder ComDividaAtivaTermoConfissaoID(int dividaAtivaTermoConfissaoID)
        {
            _dividaAtivaTermoConfissaoID = dividaAtivaTermoConfissaoID;
            return this;
        }

        internal DividaAtivaTermoConfissaoParcelaBuilder ComDividaAtivaTermoConfissao(DividaAtivaTermoConfissao dividaAtivaTermoConfissao)
        {
            _dividaAtivaTermoConfissao = dividaAtivaTermoConfissao;
            _dividaAtivaTermoConfissaoID = dividaAtivaTermoConfissao.DividaAtivaTermoConfissaoID;
            return this;
        }

        internal DividaAtivaTermoConfissaoParcelaBuilder ComNumero(int numero)
        {
            _numero = numero;
            return this;
        }

        internal DividaAtivaTermoConfissaoParcelaBuilder ComBoletoID(int boletoID)
        {
            _boletoID = boletoID;
            return this;
        }

        internal DividaAtivaTermoConfissaoParcelaBuilder ComBoleto(Boleto boleto)
        {
            _boleto = boleto;
            _boletoID = boleto.BoletoID;

            foreach (var guia in boleto.Guias)
                guias.Add(guia);
            return this;
        }

        internal DividaAtivaTermoConfissaoParcelaBuilder ComNossoNumero(string nossoNumero)
        {
            _nossoNumero = nossoNumero;
            return this;
        }

        internal DividaAtivaTermoConfissaoParcelaBuilder ComValor(decimal valor)
        {
            _valor = valor;
            return this;
        }

        internal DividaAtivaTermoConfissaoParcelaBuilder ComValorPago(decimal valorPago)
        {
            _valorPago = valorPago;
            return this;
        }

        internal DividaAtivaTermoConfissaoParcelaBuilder ComDataVencimento(DateTime dataVencimento)
        {
            _dataVencimento = dataVencimento;
            return this;
        }

        internal DividaAtivaTermoConfissaoParcelaBuilder ComDataPagamento(DateTime dataPagamento)
        {
            _dataPagamento = dataPagamento;
            return this;
        }

        internal DividaAtivaTermoConfissaoParcelaBuilder ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DividaAtivaTermoConfissaoParcelaBuilder ComDataBaixaManual(DateTime dataBaixaManual)
        {
            _dataBaixaManual = dataBaixaManual;
            return this;
        }

        internal DividaAtivaTermoConfissaoParcelaBuilder ComDataValidadeBaixaManual(DateTime dataValidadeBaixaManual)
        {
            _dataValidadeBaixaManual = dataValidadeBaixaManual;
            return this;
        }

        internal DividaAtivaTermoConfissaoParcelaBuilder ComUsuarioBaixaManualID(int usuarioBaixaManualID)
        {
            _usuarioBaixaManualID = usuarioBaixaManualID;
            return this;
        }

        internal DividaAtivaTermoConfissaoParcelaBuilder ComSituacaoBaixa(ESituacaoBoleto situacaoBaixaValorID)
        {
            _situacaoBaixaValorID = situacaoBaixaValorID;
            return this;
        }

        internal DividaAtivaTermoConfissaoParcelaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DividaAtivaTermoConfissaoParcelaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }
        internal DividaAtivaTermoConfissaoParcelaBuilder AdicionarGuia(Guia guia)
        {
            guias.Add(guia);
            return this;
        }

        internal DividaAtivaTermoConfissaoParcela Criar()
        {
            return new DividaAtivaTermoConfissaoParcela
            {
                SituacaoValorID = _situacaoValorID,
                Numero = _numero,
                TermoConfissao = _dividaAtivaTermoConfissao,
                Boleto = _boleto,
                BoletoID = _boletoID,
                DataPagamento = _dataPagamento,
                DataVencimento = _dataVencimento,
                DividaAtivaTermoConfissaoID = _dividaAtivaTermoConfissaoID,
                DividaAtivaTermoConfissaoParcelaID = _dividaAtivaTermoConfissaoParcelaID,
                Valor = _valor,
                ValorPago = _valorPago,
                SituacaoBaixaValorID = _situacaoBaixaValorID,
                UsuarioBaixaManualID = _usuarioBaixaManualID,
                DataBaixaManual = _dataBaixaManual,
                DataValidadeBaixaManual = _dataValidadeBaixaManual,
                DataCadastro = _dataCadastro,
                UsuarioCadastroID = _usuarioCadastroID,
                Guias = guias,
                NossoNumero = _nossoNumero
            };
        }
    }
}