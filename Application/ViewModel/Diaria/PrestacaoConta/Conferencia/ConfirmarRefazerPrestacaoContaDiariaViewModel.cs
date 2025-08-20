namespace Application.ViewModel.Diaria.PrestacaoConta.Conferencia
{
    using Base;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using Domain.Logic.ConstantTypes.Diaria;
    public class ConfirmarRefazerPrestacaoContaDiariaViewModel : BaseViewModel
    {
        public int DiariaSolicitacaoID { get; set; }
        public Guid Id { get; set; }

        [Display(Name = "Número Protocolo:")]
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Beneficiário:")]
        public string Beneficiario { get; set; }

        [Display(Name = "Decisão:"), AllowHtml, Required(ErrorMessage = "Campo obrigatório!")]
        public EConferenciaPrestacaoContaDiaria? Conferencia { get; set; }

        [Display(Name = "Observação/Justificativa:"), AllowHtml, Required(ErrorMessage = "Campo obrigatório!")]
        public string Observacao { get; set; }
    }
}
