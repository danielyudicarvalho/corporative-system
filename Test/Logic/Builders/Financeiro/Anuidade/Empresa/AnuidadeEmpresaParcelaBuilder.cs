namespace Test.Logic.Builders.Financeiro.Anuidade.Empresa
{
    using System.Collections.Generic;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.Financeiro.Boleto;
    using System;

    internal class AnuidadeEmpresaParcelaBuilder
    {
        private int _anuidadeEmpresaParcelaID;
        private int _anuidadeEmpresaID;
        private DateTime? _dataPagamento;
        private DateTime _dataVencimento;
        private int _numeroParcela;
        private decimal _valorPago;
        private int? _boletoID;
        private string _nossoNumero;
        private DateTime? _dataPagamentoBaixaManual;
        private DateTime? _dataValidadePagamentoBaixaManual;
        private ESituacaoAnuidade _situacaoValorID;
        private ESituacaoBaixaAnuidade? _situacaoBaixaValorID;
        private AnuidadeEmpresa _anuidadeEmpresa;
        private Boleto _boleto;
        private readonly IList<Guia> guias = new List<Guia>();

        internal static AnuidadeEmpresaParcelaBuilder CriarUmaNovaAnuidadeEmpresaParcela()
        {
            return new AnuidadeEmpresaParcelaBuilder();
        }

        internal AnuidadeEmpresaParcelaBuilder ComAnuidadeEmpresaParcelaID(int anuidadeEmpresaParcelaID)
        {
            _anuidadeEmpresaParcelaID = anuidadeEmpresaParcelaID;
            return this;
        }

        internal AnuidadeEmpresaParcelaBuilder ComAnuidadeEmpresaID(int anuidadeEmpresaID)
        {
            _anuidadeEmpresaID = anuidadeEmpresaID;
            return this;
        }

        internal AnuidadeEmpresaParcelaBuilder ComAnuidadeEmpresa(AnuidadeEmpresa anuidadeEmpresa)
        {
            _anuidadeEmpresa = anuidadeEmpresa;
            _anuidadeEmpresaID = anuidadeEmpresa.AnuidadeEmpresaID;
            return this;
        }

        internal AnuidadeEmpresaParcelaBuilder ComDataPagamento(DateTime dataPagamento)
        {
            _dataPagamento = dataPagamento;
            return this;
        }

        internal AnuidadeEmpresaParcelaBuilder ComDataVencimento(DateTime dataVencimento)
        {
            _dataVencimento = dataVencimento;
            return this;
        }

        internal AnuidadeEmpresaParcelaBuilder AdicionarGuia(Guia guia)
        {
            guias.Add(guia);
            return this;
        }


        internal AnuidadeEmpresaParcelaBuilder ComNumeroParcela(int numeroParcela)
        {
            _numeroParcela = numeroParcela;
            return this;
        }

        internal AnuidadeEmpresaParcelaBuilder ComValorPago(decimal valorPago)
        {
            _valorPago = valorPago;
            return this;
        }

        internal AnuidadeEmpresaParcelaBuilder ComBoletoID(int boletoID)
        {
            _boletoID = boletoID;
            return this;
        }

        internal AnuidadeEmpresaParcelaBuilder ComNossoNumero(string nossoNumero)
        {
            _nossoNumero = nossoNumero;
            return this;
        }

        internal AnuidadeEmpresaParcelaBuilder ComBoleto(Boleto boleto)
        {
            _boleto = boleto;
            _boletoID = boleto.BoletoID;
            _nossoNumero = boleto.NossoNumero;
            return this;
        }

        internal AnuidadeEmpresaParcelaBuilder ComDataPagamentoBaixaManual(DateTime dataPagamentoBaixaManual)
        {
            _dataPagamentoBaixaManual = dataPagamentoBaixaManual;
            return this;
        }

        internal AnuidadeEmpresaParcelaBuilder ComDataValidadePagamentoBaixaManual(DateTime dataValidadePagamentoBaixaManual)
        {
            _dataValidadePagamentoBaixaManual = dataValidadePagamentoBaixaManual;
            return this;
        }

        internal AnuidadeEmpresaParcelaBuilder ComSituacao(ESituacaoAnuidade situacaoAnuidade)
        {
            _situacaoValorID = situacaoAnuidade;
            return this;
        }

        internal AnuidadeEmpresaParcelaBuilder ComSituacaoBaixa(ESituacaoBaixaAnuidade situacaoBaixaAnuidade)
        {
            _situacaoBaixaValorID = situacaoBaixaAnuidade;
            return this;
        }

        internal AnuidadeEmpresaParcela Criar()
        {
            return new AnuidadeEmpresaParcela
            {
                AnuidadeEmpresaParcelaID = _anuidadeEmpresaParcelaID,
                AnuidadeEmpresaID = _anuidadeEmpresaID,
                DataPagamento = _dataPagamento,
                DataVencimento = _dataVencimento,
                NumeroParcela = _numeroParcela,
                ValorPago = _valorPago,
                BoletoID = _boletoID,
                DataPagamentoBaixaManual = _dataPagamentoBaixaManual,
                DataValidadePagamentoBaixaManual = _dataValidadePagamentoBaixaManual,
                SituacaoValorID = _situacaoValorID,
                SituacaoBaixaValorID = _situacaoBaixaValorID,
                AnuidadeEmpresa = _anuidadeEmpresa,
                NossoNumero = _nossoNumero,
                Boleto = _boleto,
                Guias = guias
            };
        }
    }
}