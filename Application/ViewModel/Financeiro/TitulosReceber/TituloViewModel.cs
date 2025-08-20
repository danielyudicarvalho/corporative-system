namespace Application.ViewModel.Financeiro.TitulosReceber
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Financeiro;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    public class TituloViewModel : BaseViewModel
    {
        [Display(Name = "Natureza Financeira:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int NaturezaFinanceiraID { get; set; }
        public IEnumerable<SelectListItem> NaturezasFinanceiras { get; set; } = new List<SelectListItem>();

        [Display(Name = "Tipo do Título:"), Required(ErrorMessage = "Campo Obrigatório")]
        public ETipoTitulo TipoTituloValorID { get; set; }

        [Display(Name = "Pessoa:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int PessoaID { get; set; }
        public IEnumerable<SelectListItem> Pessoas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Valor:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public decimal Valor { get; set; }

        [Display(Name = "Valor do Desconto:")]
        public decimal? ValorDesconto { get; set; }

        [Display(Name = "Valor da Multa:")]
        public decimal? ValorMulta { get; set; }

        [Display(Name = "Valor do Juros:")]
        public decimal? ValorJuros { get; set; }

        [Display(Name = "Valor do Juros a Pagar:")]
        public decimal? ValorJurosAPagar { get; set; }

        [Display(Name = "Conta Contábil Crédito:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int CreditoPlanoContasContabilID { get; set; }
        public IEnumerable<SelectListItem> ContasCredito { get; set; } = new List<SelectListItem>();

        [Display(Name = "Conta Contábil Débito:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int DebitoPlanoContasContabilID { get; set; }
        public IEnumerable<SelectListItem> ContasDebito { get; set; } = new List<SelectListItem>();

        [Display(Name = "Data de Vencimento:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataVencimento { get; set; }
        public IEnumerable<Guia> Guias { get; set; } = new List<Guia>();
        public IEnumerable<Guia> GuiasAtivas { get; set; } = new List<Guia>();
        public decimal Saldo { get; set; }
        public ETipoCriterioCobranca TipoCriterioCobrancaID { get; set; }
        public bool EhRenegociacao { get; internal set; }
        public bool EhParcelamento { get; set; }
        public ESituacaoTitulo SituacaoValorID { get; set; }
        public bool PermiteAtualizacaoDeTituloDeAnuidade { get; protected set; }

    }
}