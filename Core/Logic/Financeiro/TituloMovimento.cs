namespace Core.Logic.Financeiro
{
    using ConstantTypes;
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using ConstantTypes.Financeiro;

    public class TituloMovimento
    {
        public TituloMovimento()
        {
            ArquivosRetorno = new List<ArquivoRetornoTituloMovimento>();
        }

        public int TituloMovimentoID { get; set; }
        public int? CaixaID { get; set; }
        public int TituloID { get; set; }
        public ETipoMovimentoTitulo TipoMovimentoTituloValorID { get; set; }
        public ETipoBaixaTitulo? TipoBaixaValorID { get; set; }
        public decimal Valor { get; set; }
        public decimal? Tarifa { get; set; }
        public DateTime DataMovimento { get; set; }
        public DateTime? DataPagamento { get; set; }
        public string Descricao { get; set; }
        public ESituacaoTituloMovimento SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? CreditoPlanoContasContabilID { get; set; }
        public int? DebitoPlanoContasContabilID { get; set; }
        public int? TituloMovimentoIDPai { get; set; }
        public EFormaPagamento FormaPagamentoValorID { get; set; }
        public int? GuiaID { get; set; }
        public decimal? ValorParticionadoCrea { get; set; }

        public virtual Caixa Caixa { get; set; }
        public virtual Titulo Titulo { get; set; }
        public virtual PlanoContasContabil ContaContabilCredito { get; set; }
        public virtual PlanoContasContabil ContaContabilDebito { get; set; }
        public virtual Guia Guia { get; set; }

        public virtual ICollection<ArquivoRetornoTituloMovimento> ArquivosRetorno { get; set; }

        public bool PodeSerCancelado => Titulo.SituacaoValorID == ESituacaoTitulo.ATIVO
            && !TituloMovimentoIDPai.HasValue && SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_MANUAL && Titulo.Movimentos.All(x => x.TituloMovimentoIDPai != TituloMovimentoID);
    }
}
