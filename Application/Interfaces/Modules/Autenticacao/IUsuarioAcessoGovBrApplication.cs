namespace Application.Interfaces.Modules.Autenticacao
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;

    public interface IUsuarioAcessoGovBrApplication : IBaseApplication<UsuarioAcessoGovBr>
    {
        void AdicionarUsuarioAcessoGovBr(UsuarioAcessoGovBr usuarioAcessoGovBr, UsuarioLogado usuarioLogado);
    }
}