namespace Domain.Logic.Entities.DividaAtiva.TermoConfissao
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using RecuperacaoCredito;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class DividaAtivaTCRescindido : BaseEntity
    {
        public DividaAtivaTCRescindido() { }

        public DividaAtivaTCRescindido(RecuperacaoCredito recuperacaoCredito, int usuarioID)
        {
            RecuperacaoCredito = recuperacaoCredito;
            RecuperacaoCreditoID = recuperacaoCredito.RecuperacaoCreditoID;
            NumeroTermo = recuperacaoCredito.ProcessoAdministrativo.NumeroProtocoloFormatado;
            ValorOriginal = recuperacaoCredito.ValorTotalDevido ?? 0;
            NaturezaTermoRescindidoValorID = recuperacaoCredito.ObterNaturezaDoTermo();
            TotalParcelasOrigem = recuperacaoCredito.TotalParcelas ?? 0;
 
            foreach (var rcParcela in recuperacaoCredito.ObterParcelasAtivasSemPagamento())
                AdicionarParcela(new DividaAtivaParcelaRescindida(rcParcela, usuarioID));

            CalcularValorDevido();
            CalcularDataDoTermoInicial();
            CalcularDataPrescricao();
        }

        public DividaAtivaTCRescindido(DividaAtivaTermoConfissao termoConfissao, int usuarioID)
        {
            DividaAtivaTermoConfissao = termoConfissao;
            DividaAtivaTermoConfissaoID = termoConfissao.DividaAtivaTermoConfissaoID;
            ValorOriginal = termoConfissao.Valor;
            NumeroTermo = termoConfissao.Numero;
            NaturezaTermoRescindidoValorID = termoConfissao.ObterNaturezaDoTermo();
            TotalParcelasOrigem = termoConfissao.QuantidadeParcela;

            foreach (var rcParcela in termoConfissao.ObterParcelasAtivasSemPagamento())
                AdicionarParcela(new DividaAtivaParcelaRescindida(rcParcela, usuarioID));
            
            CalcularValorDevido();
            CalcularDataDoTermoInicial();
            CalcularDataPrescricao();
        }

        
        public int DividaAtivaID { get; set; }
        public int? RecuperacaoCreditoID { get; set; }
        public int? DividaAtivaTermoConfissaoID { get; set; }
        public ENaturezaTermoRescindido NaturezaTermoRescindidoValorID { get; set; }
        public string NumeroTermo { get; set; }
        public DateTime DataTermoInicial { get; set; }
        public DateTime DataPrescricao { get; set; }
        public int TotalParcelasOrigem { get; set; }
        public decimal ValorOriginal { get; set; }
        public decimal ValorDevido { get; set; }

        public virtual RecuperacaoCredito RecuperacaoCredito { get; set; }
        public virtual DividaAtivaTermoConfissao DividaAtivaTermoConfissao { get; set; }

        public virtual DividaAtiva DividaAtiva { get; set; }

        public virtual ICollection<DividaAtivaParcelaRescindida> Parcelas { get; set; } = new List<DividaAtivaParcelaRescindida>();

        public IEnumerable<DividaAtivaParcelaRescindida> ParcelasAtivas =>
            Parcelas.Where(x => x.SituacaoValorID == ESituacaoDividaAtivaParcelaRescindida.ATIVO);

        internal void AdicionarParcela(DividaAtivaParcelaRescindida parcela)
        {
            if (parcela.EstadoValido())
                Parcelas.Add(parcela);
            else
            {
                AdicionarMensagens(parcela.ObterMensagens());
                EhValido = false;
            }
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(NumeroTermo))
                AdicionarQuebraDeRegra("Informe o Número do termo!");

            if (NaturezaTermoRescindidoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Natureza do Termo!");

            if(TotalParcelasOrigem <=0)
                AdicionarQuebraDeRegra("Informe o Total de Parcelas do Termo Rescindido!");

            if (ValorOriginal <= 0)
                AdicionarQuebraDeRegra("Informe o valor original!");

            if (ValorDevido <= 0)
                AdicionarQuebraDeRegra("Informe o valor devido!");

            if (DataPrescricao == MinValue)
                AdicionarQuebraDeRegra("Informe a Data da prescrição!");

            if (DataTermoInicial == MinValue)
                AdicionarQuebraDeRegra("Informe a Data do termo inicial!");

            if (!ParcelasAtivas.Any())
                AdicionarQuebraDeRegra("Informe (a)s Parcela(s) em aberto do Termo!");
            else
            {
                foreach (var parcela in ParcelasAtivas)
                {
                    if (parcela.EstadoValido()) continue;

                    AdicionarMensagens(parcela.ObterMensagens());
                    EhValido = false;
                }
            }

            return EhValido;
        }

        private void CalcularDataPrescricao()
        {
            DataPrescricao = DataTermoInicial.CalcularPrazoPrescricional();
        }

        private void CalcularDataDoTermoInicial()
        {
            if(!Parcelas.Any()) return;

            DataTermoInicial = Parcelas.Min(x => x.DataVencimento);
        }

        private void CalcularValorDevido()
        {
            if (!Parcelas.Any()) return;

            ValorDevido = Parcelas.Sum(x => x.Valor);
        }
    }
}