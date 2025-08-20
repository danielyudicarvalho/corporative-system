namespace Domain.Logic.Services.Autenticacao
{
    using Architecture;
    using Entities.Autenticacao;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Service.Modules.Autenticacao;

    public class UsuarioAcessoGovBrService : BaseService<UsuarioAcessoGovBr>, IUsuarioAcessoGovBrService
    {
        private readonly IUsuarioAcessoGovBrRepository repository;
        public UsuarioAcessoGovBrService(IUsuarioAcessoGovBrRepository repository) : base(repository)
        {
            this.repository = repository;
        }

        public UsuarioAcessoGovBr Inserir(UsuarioAcessoGovBr usuarioAcessoGovBr, UsuarioLogado usuarioLogado)
        {
            if (repository.Inserir(usuarioAcessoGovBr)) return usuarioAcessoGovBr;

            return null;
        }
    }
}