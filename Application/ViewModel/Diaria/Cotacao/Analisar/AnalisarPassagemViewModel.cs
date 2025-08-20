namespace Application.ViewModel.Diaria.Cotacao.Analisar
{
    using Base;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class AnalisarPassagemViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Escolha:")]
        public string Opcao { get; set; }

        public List<AnalisarPassagemRoteiroViewModel> Passagens { get; set; } = new List<AnalisarPassagemRoteiroViewModel>();
    }
}