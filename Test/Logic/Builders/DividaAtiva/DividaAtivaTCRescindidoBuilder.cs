namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using Domain.Logic.Entities.RecuperacaoCredito;
    using System;
    using System.Collections.Generic;
    public class DividaAtivaTCRescindidoBuilder
    {
        private int dividaAtivaID;
        private int? recuperacaoCreditoID;
        private int? dividaAtivaTermoConfissaoID;
        private string numeroTermo;
        private DateTime dataTermoInicial;
        private DateTime dataPrescricao;
        private decimal valorOriginal;
        private decimal valorDevido;
        private ENaturezaTermoRescindido naturezaTermoRescindidoValorID;
        private int totalParcelasOrigem;
        private RecuperacaoCredito recuperacaoCredito;
        private DividaAtivaTermoConfissao dividaAtivaTermoConfissao;
        private DividaAtiva dividaAtiva;
        private readonly IList<DividaAtivaParcelaRescindida> parcelas  = new List<DividaAtivaParcelaRescindida>();

        public static DividaAtivaTCRescindidoBuilder CriarUmaNovaDividaAtivaTcRescindidoBuilder()
        {
            return new DividaAtivaTCRescindidoBuilder();
        }

        public DividaAtivaTCRescindidoBuilder ComDividaAtivaID(int dividaAtivaID)
        {
            this.dividaAtivaID = dividaAtivaID;
            return this;
        }

        public DividaAtivaTCRescindidoBuilder ComRecuperacaoCreditoID(int recuperacaoCreditoID)
        {
            this.recuperacaoCreditoID = recuperacaoCreditoID;
            return this;
        }

        public DividaAtivaTCRescindidoBuilder ComDividaAtivaTermoConfissaoID(int dividaAtivaTermoConfissaoID)
        {
            this.dividaAtivaTermoConfissaoID = dividaAtivaTermoConfissaoID;
            return this;
        }
        public DividaAtivaTCRescindidoBuilder ComNumeroTermo(string numeroTermo)
        {
            this.numeroTermo = numeroTermo;
            return this;
        }


        public DividaAtivaTCRescindidoBuilder ComNaturezaTermoRescindidoValorID(ENaturezaTermoRescindido naturezaTermoRescindidoValorID)
        {
            this.naturezaTermoRescindidoValorID = naturezaTermoRescindidoValorID;
            return this;
        }

        public DividaAtivaTCRescindidoBuilder ComTotalParcelasOrigem(int totalParcelasOrigem)
        {
            this.totalParcelasOrigem = totalParcelasOrigem;
            return this;
        }

        public DividaAtivaTCRescindidoBuilder ComDataTermoInicial(DateTime dataTermoInicial)
        {
            this.dataTermoInicial = dataTermoInicial;
            return this;
        }

        public DividaAtivaTCRescindidoBuilder ComDataPrescricao(DateTime dataPrescricao)
        {
            this.dataPrescricao = dataPrescricao;
            return this;
        }

        public DividaAtivaTCRescindidoBuilder ComValorOriginal(decimal valorOriginal)
        {
            this.valorOriginal = valorOriginal;
            return this;
        }

        public DividaAtivaTCRescindidoBuilder ComValorDevido(decimal valorDevido)
        {
            this.valorDevido = valorDevido;
            return this;
        }
        public DividaAtivaTCRescindidoBuilder ComRecuperacaoCredito(RecuperacaoCredito recuperacaoCredito)
        {
            this.recuperacaoCredito = recuperacaoCredito;
            return this;
        }
        public DividaAtivaTCRescindidoBuilder ComDividaAtivaTermoConfissao(DividaAtivaTermoConfissao dividaAtivaTermoConfissao)
        {
            this.dividaAtivaTermoConfissao = dividaAtivaTermoConfissao;
            return this;
        }
        public DividaAtivaTCRescindidoBuilder ComDividaAtiva(DividaAtiva dividaAtiva)
        {
            this.dividaAtiva = dividaAtiva;
            return this;
        }

        public DividaAtivaTCRescindidoBuilder AdicionarParcela(DividaAtivaParcelaRescindida parcela)
        {
            parcelas.Add(parcela);
            return this;
        }

        public DividaAtivaTCRescindido Criar()
        {
            return new DividaAtivaTCRescindido
            {
                DividaAtivaID = dividaAtivaID,
                RecuperacaoCreditoID = recuperacaoCreditoID,
                DividaAtivaTermoConfissaoID = dividaAtivaTermoConfissaoID,
                NumeroTermo = numeroTermo,
                DataTermoInicial = dataTermoInicial,
                DataPrescricao = dataPrescricao,
                ValorOriginal = valorOriginal,
                ValorDevido = valorDevido,
                RecuperacaoCredito = recuperacaoCredito,
                DividaAtivaTermoConfissao = dividaAtivaTermoConfissao,
                DividaAtiva = dividaAtiva,
                Parcelas =  parcelas,
                NaturezaTermoRescindidoValorID =  naturezaTermoRescindidoValorID,
                TotalParcelasOrigem = totalParcelasOrigem
            };
        }

    }
}
