namespace Application.ViewModel.Autenticacao.Usuario
{
    using Base;
    using Domain.Logic.ConstantTypes.Administracao;
    using System.ComponentModel.DataAnnotations;

    public class InserirUsuarioConfiguracaoNotificacaoViewModel : BaseViewModel
    {
        [Display(Name = "Tipo:")]
        public ETipoConfiguracaoNotificacao TipoValorID { get; set; }

        [Display(Name = "Receber notificação e-mail?")]
        public bool ReceberNotificacaoEmail { get; set; }

        [Display(Name = "Receber notificação e-CREA?")]
        public bool ReceberNotificacaoSistema { get; set; }
    }
}