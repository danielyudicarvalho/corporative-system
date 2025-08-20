namespace Test.Logic.Builders.RecuperacaoCredito
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Financeiro.Boleto;
    using Domain.Logic.Entities.RecuperacaoCredito;
    using System;
    using System.Collections.Generic;

    internal class RecuperacaoCreditoParcelaBuilder
    {
        private int _recuperacaoCreditoParcelaID;
        private int _recuperacaoCreditoID;
        private decimal _valor;
        private int _numeroParcela;
        private DateTime _dataVencimento;
        private decimal? _valorPago;
        private DateTime? _dataPagamento;
        private int? _boletoID;
        private ETipoRecuperacaoCreditoParcela _tipoParcelaValorID;
        private ESituacaoRecuperacaoCreditoParcela _situacaoValorID;
        private DateTime? _dataBaixaManual;
        private DateTime? _dataValidadeBaixaManual;
        private int? _usuarioBaixaManualID;
        private ESituacaoBaixaRecuperacaoCredito? _situacaoBaixaValorID;
        private RecuperacaoCredito _recuperacaoCredito;
        private Boleto _boleto;
        private readonly List<Guia> _guias = new List<Guia>();

        internal static RecuperacaoCreditoParcelaBuilder CriarUmaNovaRecuperacaoCreditoParcela()
        {
            return new RecuperacaoCreditoParcelaBuilder();
        }

        internal RecuperacaoCreditoParcelaBuilder ComRecuperacaoCreditoParcelaID(int recuperacaoCreditoParcelaID)
        {
            _recuperacaoCreditoParcelaID = recuperacaoCreditoParcelaID;
            return this;
        }

        internal RecuperacaoCreditoParcelaBuilder ComRecuperacaoCreditoID(int recuperacaoCreditoID)
        {
            _recuperacaoCreditoID = recuperacaoCreditoID;
            return this;
        }

        internal RecuperacaoCreditoParcelaBuilder ComRecuperacaoCredito(RecuperacaoCredito recuperacaoCredito)
        {
            _recuperacaoCredito = recuperacaoCredito;
            _recuperacaoCreditoID = recuperacaoCredito.RecuperacaoCreditoID;
            return this;
        }

        internal RecuperacaoCreditoParcelaBuilder ComValor(decimal valor)
        {
            _valor = valor;
            return this;
        }

        internal RecuperacaoCreditoParcelaBuilder ComNumeroParcela(int numeroParcela)
        {
            _numeroParcela = numeroParcela;
            return this;
        }

        internal RecuperacaoCreditoParcelaBuilder ComDataVencimento(DateTime dataVencimento)
        {
            _dataVencimento = dataVencimento;
            return this;
        }

        internal RecuperacaoCreditoParcelaBuilder ComValorPago(decimal valorPago)
        {
            _valorPago = valorPago;
            return this;
        }

        internal RecuperacaoCreditoParcelaBuilder ComDataPagamento(DateTime dataPagamento)
        {
            _dataPagamento = dataPagamento;
            return this;
        }

        internal RecuperacaoCreditoParcelaBuilder ComBoletoID(int boletoID)
        {
            _boletoID = boletoID;
            return this;
        }

        internal RecuperacaoCreditoParcelaBuilder ComBoleto(Boleto boleto)
        {
            _boleto = boleto;
            _boletoID = boleto.BoletoID;
            return this;
        }

        internal RecuperacaoCreditoParcelaBuilder ComTipoParcela(ETipoRecuperacaoCreditoParcela tipoParcelaValorID)
        {
            _tipoParcelaValorID = tipoParcelaValorID;
            return this;
        }

        internal RecuperacaoCreditoParcelaBuilder ComSituacao(ESituacaoRecuperacaoCreditoParcela situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal RecuperacaoCreditoParcelaBuilder ComDataBaixaManual(DateTime dataBaixaManual)
        {
            _dataBaixaManual = dataBaixaManual;
            return this;
        }

        internal RecuperacaoCreditoParcelaBuilder ComDataValidadeBaixaManual(DateTime dataValidadeBaixaManual)
        {
            _dataValidadeBaixaManual = dataValidadeBaixaManual;
            return this;
        }

        internal RecuperacaoCreditoParcelaBuilder ComUsuarioBaixaManualID(int usuarioBaixaManualID)
        {
            _usuarioBaixaManualID = usuarioBaixaManualID;
            return this;
        }

        internal RecuperacaoCreditoParcelaBuilder ComSituacaoBaixa(ESituacaoBaixaRecuperacaoCredito situacaoBaixaValorID)
        {
            _situacaoBaixaValorID = situacaoBaixaValorID;
            return this;
        }

        internal RecuperacaoCreditoParcelaBuilder AdicionarGuia(Guia guia)
        {
            _guias.Add(guia);
            return this;
        }

        internal RecuperacaoCreditoParcela Criar()
        {
            return new RecuperacaoCreditoParcela
            {
                Boleto = _boleto,
                BoletoID = _boletoID,
                DataPagamento = _dataPagamento,
                DataVencimento = _dataVencimento,
                DataBaixaManual = _dataBaixaManual,
                DataValidadeBaixaManual = _dataValidadeBaixaManual,
                Guias = _guias,
                NumeroParcela = _numeroParcela,
                RecuperacaoCredito = _recuperacaoCredito,
                RecuperacaoCreditoID = _recuperacaoCreditoID,
                RecuperacaoCreditoParcelaID = _recuperacaoCreditoParcelaID,
                SituacaoValorID = _situacaoValorID,
                SituacaoBaixaValorID = _situacaoBaixaValorID,
                TipoParcelaValorID = _tipoParcelaValorID,
                UsuarioBaixaManualID = _usuarioBaixaManualID,
                Valor = _valor,
                ValorPago = _valorPago
            };
        }
    }
}