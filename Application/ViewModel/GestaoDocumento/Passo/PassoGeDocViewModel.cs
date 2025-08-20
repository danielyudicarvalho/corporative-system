namespace Application.ViewModel.GestaoDocumento.Passo
{
    using Base;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class PassoGeDocViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }

        [Display(Name = "Área:")]
        public string Area { get; set; }

        [Display(Name = "Serviço:")]
        public string Servico { get; set; }

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }
    }
}