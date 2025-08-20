namespace Application.ViewModel.Fiscalizacao.DefesaRecurso
{
    using System.ComponentModel.DataAnnotations;
    using Base;

    public class InformarNumeroProtocoloDefesaRecursoViewModel : BaseViewModel
    {
        public string Numero { get; set; }

        [Required(ErrorMessage = "Informe o número da figura acima!"), Display(Name = "Verificação de segurança:")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Número do Protocolo:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "CPF/CNPJ:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string CpfCnpj { get; set; }

        public bool EhDefesaExterna => UsuarioLogado == null || UsuarioLogado.UsuarioID == 0;
    }
}