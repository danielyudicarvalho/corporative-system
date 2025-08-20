namespace Application.ViewModel.Financeiro.Remessa
{
    using Domain.Logic.Entities.Financeiro.Poco;
    using FluentDateTime;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class RemessaViewModel
    {
        public RemessaViewModel()
        {
            DataInicio = DateTime.Today;
            DataFinal = DateTime.Now.LastDayOfMonth();
        }

        [Display(Name = "Data Início:")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "A partir do valor:")]
        public decimal? Valor { get; set; }

        [Display(Name = "Boletos para impressão na caixa?")]
        public bool BoletosParaImpressaoCaixa { get; set; }

        public List<RemessaQuantidade> QuantidadeRemessas { get; set; }
    }
}