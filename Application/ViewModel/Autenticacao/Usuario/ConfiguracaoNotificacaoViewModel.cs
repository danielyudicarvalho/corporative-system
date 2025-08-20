namespace Application.ViewModel.Autenticacao.Usuario
{
    using Base;
    using System.Collections.Generic;

    public class ConfiguracaoNotificacaoViewModel : BaseViewModel
    {
        public List<InserirUsuarioConfiguracaoNotificacaoViewModel> Configuracoes { get; set; } = new List<InserirUsuarioConfiguracaoNotificacaoViewModel>();
    }
}