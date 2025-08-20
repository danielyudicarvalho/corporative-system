namespace Application.ViewModel.Anuidade.Cobranca.Divida
{
    using Application.ViewModel.Anuidade.Cobranca.EnviarDividaAtiva;
    using Application.ViewModel.Base;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    public class ConsultaCobrancaParaEnviarParaDividaAtivaViewModel : BaseViewModel
    {
        [Display(Name = "Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Período:")]
        public DateTime? PeriodoInicial { get; set; }

        [Display(Name = "Período:")]
        public DateTime? PeriodoFinal { get; set; }

        [Display(Name = "Exercício:")]
        public int? Exercicio { get; set; }

        public List<int> Ids { get; set; } = new List<int>();

        public List<EnviarDividaAtivaAnuidadeCobrancaViewModel> Cobrancas { get; set; } = new List<EnviarDividaAtivaAnuidadeCobrancaViewModel>();

    }
}
