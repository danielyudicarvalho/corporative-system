namespace Application.Logic.Autenticacao
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Autenticacao;
    using Interfaces.Modules.Autenticacao;

    public class UsuarioAcessoGovBrApplication : BaseApplication<UsuarioAcessoGovBr>, IUsuarioAcessoGovBrApplication
    {
        private readonly IUsuarioAcessoGovBrService service;
        private readonly IUsuarioAcessoGovBrRepository repository;

        public UsuarioAcessoGovBrApplication(IUsuarioAcessoGovBrService service, IUsuarioAcessoGovBrRepository repository)
        {
            this.service    = service;
            this.repository = repository;
        }

        public void AdicionarUsuarioAcessoGovBr(UsuarioAcessoGovBr usuarioAcessoGovBr, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Inserir(usuarioAcessoGovBr, usuarioLogado);
        }

    }
}