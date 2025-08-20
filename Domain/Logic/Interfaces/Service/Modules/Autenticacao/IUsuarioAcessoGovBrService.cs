namespace Domain.Logic.Interfaces.Service.Modules.Autenticacao
{
    using Architecture;
    using Entities.Autenticacao;
    public interface IUsuarioAcessoGovBrService : IBaseService<UsuarioAcessoGovBr>
    {
        UsuarioAcessoGovBr Inserir(UsuarioAcessoGovBr usuarioAcessoGovBr, UsuarioLogado usuarioLogado);
    }
}