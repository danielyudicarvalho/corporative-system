namespace Application.ViewModel.Diaria.Reembolso
{
    using Base;
    using Cadastro.Arquivo.Anexo;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class SolicitarReembolsoDiariaViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string Beneficiario { get; set; }

        [Display(Name = "Valor Total para Reembolso:"), Required(ErrorMessage = "Campo obrigatório!")]
        public decimal? Valor { get; set; }

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!"), AllowHtml]
        public string Justificativa { get; set; }

        [Display(Name = "Anexos:"), Required(ErrorMessage = "Campo obrigatório!")]
        public List<NovoAnexoViewModel> Anexos { get; set; } = new List<NovoAnexoViewModel>();
    }
}