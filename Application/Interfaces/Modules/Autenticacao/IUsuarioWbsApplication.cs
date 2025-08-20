namespace Application.Interfaces.Modules.Autenticacao
{
    using ViewModel.Autenticacao.Usuario;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;

    public interface IUsuarioWbsApplication : IBaseApplication<UsuarioWbs>
    {
        UsuarioWbsViewModel ValidarChaveAcessoEUrl(string chaveAcesso, string url);
    }
}