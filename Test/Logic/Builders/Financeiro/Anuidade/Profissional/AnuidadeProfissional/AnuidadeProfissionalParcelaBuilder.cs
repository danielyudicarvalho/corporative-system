namespace Test.Logic.Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional
{
    using System.Collections.Generic;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.Financeiro.Boleto;
    using System;

    internal class AnuidadeProfissionalParcelaBuilder
    {
        private int _anuidadeProfissionalParcelaID;
        private int _anuidadeProfissionalID;
        private DateTime? _dataPagamento;
        private DateTime _dataVencimento;
        private int _numeroParcela;
        private decimal _valorPago;
        private DateTime? _dataEnvioConfea;
        private ESituacaoEnvioRecebimento _situacaoEnvioRecebimentoValorID;
        private int? _boletoID;
        private DateTime? _dataPagamentoBaixaManual;
        private DateTime? _dataValidadePagamentoBaixaManual;
        private ESituacaoAnuidade _situacaoValorID;
        private ESituacaoBaixaAnuidade? _situacaoBaixaValorID;
        private string _nossoNumero;
        private AnuidadeProfissional _anuidadeProfissional;
        private Boleto _boleto;
        private readonly IList<Guia> guias = new List<Guia>();

        internal static AnuidadeProfissionalParcelaBuilder CriarUmaNovaAnuidadeProfissionalParcela()
        {
            return new AnuidadeProfissionalParcelaBuilder();
        }

        internal AnuidadeProfissionalParcelaBuilder ComAnuidadeProfissionalParcelaID(int anuidadeProfissionalParcelaID)
        {
            _anuidadeProfissionalParcelaID = anuidadeProfissionalParcelaID;
            return this;
        }

        internal AnuidadeProfissionalParcelaBuilder ComAnuidadeProfissionalID(int anuidadeProfissionalID)
        {
            _anuidadeProfissionalID = anuidadeProfissionalID;
            return this;
        }

        internal AnuidadeProfissionalParcelaBuilder ComAnuidadeProfissional(AnuidadeProfissional anuidadeProfissional)
        {
            _anuidadeProfissional = anuidadeProfissional;
            _anuidadeProfissionalID = anuidadeProfissional.AnuidadeProfissionalID;
            return this;
        }

        internal AnuidadeProfissionalParcelaBuilder ComDataPagamento(DateTime dataPagamento)
        {
            _dataPagamento = dataPagamento;
            return this;
        }

        internal AnuidadeProfissionalParcelaBuilder ComDataVencimento(DateTime dataVencimento)
        {
            _dataVencimento = dataVencimento;
            return this;
        }

        internal AnuidadeProfissionalParcelaBuilder ComNumeroParcela(int numeroParcela)
        {
            _numeroParcela = numeroParcela;
            return this;
        }

        internal AnuidadeProfissionalParcelaBuilder ComValorPago(decimal valorPago)
        {
            _valorPago = valorPago;
            return this;
        }

        internal AnuidadeProfissionalParcelaBuilder ComDataEnvioConfea(DateTime dataEnvioConfea)
        {
            _dataEnvioConfea = dataEnvioConfea;
            return this;
        }

        internal AnuidadeProfissionalParcelaBuilder ComSituacaoEnvioRecebimento(ESituacaoEnvioRecebimento situacaoEnvioValorID)
        {
            _situacaoEnvioRecebimentoValorID = situacaoEnvioValorID;
            return this;
        }

        internal AnuidadeProfissionalParcelaBuilder ComBoletoID(int boletoID)
        {
            _boletoID = boletoID;
            return this;
        }

        internal AnuidadeProfissionalParcelaBuilder ComNossoNumero(string nossoNumero)
        {
            _nossoNumero = nossoNumero;
            return this;
        }

        internal AnuidadeProfissionalParcelaBuilder ComBoleto(Boleto boleto)
        {
            _boleto = boleto;
            _boletoID = boleto.BoletoID;
            _nossoNumero = boleto.NossoNumero;
            return this;
        }

        internal AnuidadeProfissionalParcelaBuilder ComDataPagamentoBaixaManual(DateTime dataPagamentoBaixaManual)
        {
            _dataPagamentoBaixaManual = dataPagamentoBaixaManual;
            return this;
        }

        internal AnuidadeProfissionalParcelaBuilder ComDataValidadePagamentoBaixaManual(DateTime dataValidadePagamentoBaixaManual)
        {
            _dataValidadePagamentoBaixaManual = dataValidadePagamentoBaixaManual;
            return this;
        }

        internal AnuidadeProfissionalParcelaBuilder ComSituacao(ESituacaoAnuidade situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal AnuidadeProfissionalParcelaBuilder ComSituacaoBaixa(ESituacaoBaixaAnuidade situacaoBaixaValorID)
        {
            _situacaoBaixaValorID = situacaoBaixaValorID;
            return this;
        }

        internal AnuidadeProfissionalParcelaBuilder AdicionarGuia(Guia guia)
        {
            guias.Add(guia);
            return this;
        }

        internal AnuidadeProfissionalParcela Criar()
        {
            return new AnuidadeProfissionalParcela
            {
                AnuidadeProfissionalParcelaID = _anuidadeProfissionalParcelaID,
                AnuidadeProfissionalID = _anuidadeProfissionalID,
                DataPagamento = _dataPagamento,
                DataVencimento = _dataVencimento,
                NumeroParcela = _numeroParcela,
                ValorPago = _valorPago,
                DataEnvioRecebimento = _dataEnvioConfea,
                SituacaoEnvioRecebimentoValorID = _situacaoEnvioRecebimentoValorID,
                BoletoID = _boletoID,
                DataPagamentoBaixaManual = _dataPagamentoBaixaManual,
                DataValidadePagamentoBaixaManual = _dataValidadePagamentoBaixaManual,
                SituacaoValorID = _situacaoValorID,
                SituacaoBaixaValorID = _situacaoBaixaValorID,
                NossoNumero = _nossoNumero,
                Boleto = _boleto,
                AnuidadeProfissional = _anuidadeProfissional,
                Guias = guias
            };
        }
    }
}