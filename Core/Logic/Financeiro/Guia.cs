using Core.Logic.ConstantTypes.Financeiro;

namespace Core.Logic.Financeiro
{
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class Guia
    {
        public Guia()
        {
            Movimentos = new List<TituloMovimento>();
        }

        public int GuiaID { get; set; }
        public int CriterioCobrancaID { get; set; }
        public int TituloID { get; set; }
        public decimal Valor { get; set; }
        public decimal? ValorDesconto { get; set; }
        public decimal? ValorMulta { get; set; }
        public decimal? ValorJuros { get; set; }
        public int NumeroParcela { get; set; }
        public EFormaPagamento FormaPagamentoValorID { get; set; }
        public DateTime DataVencimento { get; set; }
        public ESituacaoGuia SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public int NaturezaFinanceiraID { get; set; }
        public int CreditoPlanoContasContabilID { get; set; }
        public int DebitoPlanoContasContabilID { get; set; }
        public int? BoletoID { get; set; }
        public int? BoletoSubstitutoID { get; set; }

        public virtual Titulo Titulo { get; set; }
        public virtual CriterioCobranca CriterioCobranca { get; set; }
        public virtual NaturezaFinanceira NaturezaFinanceira { get; set; }
        public virtual PlanoContasContabil CreditoPlanoContasContabil { get; set; }
        public virtual PlanoContasContabil DebitoPlanoContasContabil { get; set; }
        public virtual Boleto Boleto { get; set; }
        public virtual Boleto BoletoSubstituto { get; set; }

        public virtual ICollection<TituloMovimento> Movimentos { get; set; }

        public decimal SaldoGuia => Valor - Movimentos.Sum(x => x.Valor);
        public decimal SaldoPagamentoGuia => Valor - Movimentos.Where(x => !x.TipoBaixaValorID.HasValue && x.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO).Sum(u => u.Valor);
        public decimal ValorPagoComArquivoDeRetornoSemDesconto => Movimentos.Where(m => ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO == m.SituacaoValorID && m.TipoBaixaValorID != ETipoBaixaTitulo.Desconto).Sum(x => x.Valor);
        public decimal ValorPagoComArquivoDeRetornoComDesconto => Movimentos.Where(m => ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO == m.SituacaoValorID).Sum(m => m.Valor);
        public decimal ValorPagoSemDesconto => Movimentos.Where(m => m.TipoBaixaValorID != ETipoBaixaTitulo.Desconto).Sum(x => x.Valor);
        public decimal ValorPagoComDesconto => Movimentos.Sum(m => m.Valor);
    }
}