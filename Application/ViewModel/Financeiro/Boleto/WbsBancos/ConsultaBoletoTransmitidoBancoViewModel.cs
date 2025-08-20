namespace Application.ViewModel.Financeiro.Boleto.WbsBancos
{
    using Base;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaBoletoTransmitidoBancoViewModel : BaseViewModel
    {
        public string RetornoConsulta { get; set; }
        public string Banco { get; set; }

        [Display(Name = "Nosso Número:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string NossoNumero { get; set; }
    }
}