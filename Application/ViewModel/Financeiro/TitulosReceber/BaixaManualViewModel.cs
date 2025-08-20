using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Logic.ConstantTypes.Financeiro;
using Domain.Logic.Entities.Financeiro;
using Domain.Logic.Entities.Financeiro.Poco;

namespace Application.ViewModel.Financeiro.TitulosReceber
{
    public class BaixaManualViewModel
    {
        public BaixaManualViewModel()
        {
            NaturezasFinanceiras = new List<NaturezaFinanceira>();
            Parcelas = new List<ParcelaBaixaManualPoco>();
        }

        public int TituloID { get; set; }
        public decimal Saldo { get; set; }
        public int TotalParcelas { get; set; }
        public ETipoCriterioCobrancaAnuidade TipoCriterioCobrancaAnuidade { get; set; }
        public IEnumerable<ParcelaBaixaManualPoco> Parcelas { get; set; }

        [Display(Name = "Data da Baixa:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataCredito { get; set; }

        [Display(Name = "Tipo da Baixa:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public ETipoBaixaTituloManual? TipoBaixaValorID { get; set; }

        [Display(Name = "Valor:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public decimal Valor { get; set; }

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Justificativa { get; set; }

        [Display(Name = "Natureza Financeira:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int NaturezaFinanceiraID { get; set; }
        public IEnumerable<NaturezaFinanceira> NaturezasFinanceiras { get; set; }
    }
}