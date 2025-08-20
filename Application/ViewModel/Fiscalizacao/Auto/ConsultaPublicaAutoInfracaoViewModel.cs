namespace Application.ViewModel.Fiscalizacao.Auto
{
    using Base;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaPublicaAutoInfracaoViewModel : BaseViewModel
    {
        [Required(ErrorMessage = "Informe o número da figura acima!"), Display(Name = "Verificação de segurança:")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Nº Auto de Infração:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "CPF/CNPJ Autuado:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string CpfCnpj { get; set; }

        public AutoInfracao AutoInfracao { get; set; }
    }
}