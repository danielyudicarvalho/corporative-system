namespace Application.ViewModel.Financeiro.Remessa
{
    using Base;
    using Domain.Logic.Entities.Financeiro;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    public class ConsultaRemessaViewModel : BaseViewModel
    {
        [Display(Name = "Número da Remessa:")]
        public string NumeroRemessa { get; set; }

        [Display(Name = "Data Início:")]
        public DateTime? DataCadastro { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFim { get; set; }

        [Display(Name = "Obter boletos para impressão na caixa?")]
        public bool BoletosParaImpressaoCaixa { get; set; }

        public IQueryable<Remessa> Remessas { get; set; }
    }
}