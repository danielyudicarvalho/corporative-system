using Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea;

namespace Test.Logic.Builders.Financeiro.Anuidade.Profissional.BaixaAnuidadeOutroCrea
{
    using System;
    using Domain.Logic.ConstantTypes;

    internal class SolicitacaoBaixaAnuidadeParcelaBuilder
    {
        private int SolicitacaoBaixaAnuidadeParcelaID { get; set; }
        private int SolicitacaoBaixaAnuidadeID { get; set; }
        private DateTime? DataPagamento { get; set; }
        private DateTime DataVencimento { get; set; }
        private int NumeroParcela { get; set; }
        private ESituacaoSolicitacaoBaixaAnuidadeParcela SituacaoValorID { get; set; }
        private ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao? SituacaoAprovacaoValorID { get; set; }

        internal static SolicitacaoBaixaAnuidadeParcelaBuilder CriarUmaNovaSolicitacaoBaixaAnuidadeParcela()
        {
            return new SolicitacaoBaixaAnuidadeParcelaBuilder();
        }

        internal SolicitacaoBaixaAnuidadeParcelaBuilder ComSolicitacaoBaixaAnuidadeParcelaID(int solicitacaoBaixaAnuidadeParcelaID)
        {
            SolicitacaoBaixaAnuidadeParcelaID = solicitacaoBaixaAnuidadeParcelaID;
            return this;
        }

        internal SolicitacaoBaixaAnuidadeParcelaBuilder ComSolicitacaoBaixaAnuidadeID(int solicitacaoBaixaAnuidadeID)
        {
            SolicitacaoBaixaAnuidadeID = solicitacaoBaixaAnuidadeID;
            return this;
        }

        internal SolicitacaoBaixaAnuidadeParcelaBuilder ComDataPagamento(DateTime? dataPagamento)
        {
            DataPagamento = dataPagamento;
            return this;
        }

        internal SolicitacaoBaixaAnuidadeParcelaBuilder ComDataVencimento(DateTime dataVencimento)
        {
            DataVencimento = dataVencimento;
            return this;
        }

        internal SolicitacaoBaixaAnuidadeParcelaBuilder ComNumeroParcela(int numeroParcela)
        {
            NumeroParcela = numeroParcela;
            return this;
        }

        internal SolicitacaoBaixaAnuidadeParcelaBuilder ComSituacao(ESituacaoSolicitacaoBaixaAnuidadeParcela situacaoValorID)
        {
            SituacaoValorID = situacaoValorID;
            return this;
        }

        internal SolicitacaoBaixaAnuidadeParcelaBuilder ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao situacaoAprovacaoValorID)
        {
            SituacaoAprovacaoValorID = situacaoAprovacaoValorID;
            return this;
        }

        internal SolicitacaoBaixaAnuidadeParcela Criar()
        {
            return new SolicitacaoBaixaAnuidadeParcela
            {
                SolicitacaoBaixaAnuidadeParcelaID = SolicitacaoBaixaAnuidadeParcelaID,
                SolicitacaoBaixaAnuidadeID = SolicitacaoBaixaAnuidadeID,
                DataPagamento = DataPagamento,
                DataVencimento = DataVencimento,
                NumeroParcela = NumeroParcela,
                SituacaoAprovacaoValorID = SituacaoAprovacaoValorID,
                SituacaoValorID = SituacaoValorID
            };
        }
    }
}