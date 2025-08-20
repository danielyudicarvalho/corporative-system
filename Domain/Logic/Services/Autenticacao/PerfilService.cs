namespace Domain.Logic.Services.Autenticacao
{
    using Domain.Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Autenticacao;

    public class PerfilService : BaseService<Perfil>, IPerfilService
    {
        private readonly IPerfilRepository repository;

        public PerfilService(IPerfilRepository repository) : base(repository) 
        {
            this.repository = repository;
        }

        public Perfil Inserir(Perfil perfil, UsuarioLogado usuarioLogado)
        {
            if (!perfil.EstadoValido()) return perfil;

            perfil.ConfigurarCadastro(usuarioLogado.UsuarioID);

            if (repository.Inserir(perfil))
                perfil.AdicionarMensagemDeSucesso("Perfil cadastrado com sucesso!");
            else
                perfil.AdicionarQuebraDeRegra("Não foi possível cadastrar o perfil!");

            return perfil;

        }

        public Perfil Editar(Perfil perfil, UsuarioLogado usuarioLogado)
        {
            if (!perfil.EstadoValido()) return perfil;

            var perfilDb = ObterPorID(perfil.PerfilID);
            if (!perfilDb.EhValido)
                return perfilDb;
            

            perfilDb.Editar(perfil, usuarioLogado.UsuarioID);

            if (repository.Atualizar(perfilDb))
                perfilDb.AdicionarMensagemDeSucesso("Perfil atualizado com sucesso!");
            else
                perfilDb.AdicionarQuebraDeRegra("Não foi possível atualizar o perfil!");

            return perfilDb;
        }
       

        public Perfil Cancelar(int perfilID, UsuarioLogado usuarioLogado)
        {
            var perfilDb = ObterPorID(perfilID);
            if (!perfilDb.EhValido)
                return perfilDb;

            perfilDb.Cancelar(usuarioLogado.UsuarioID);

            if (repository.Atualizar(perfilDb))
                perfilDb.AdicionarMensagemDeSucesso("Perfil cancelado com sucesso!");
            else
                perfilDb.AdicionarQuebraDeRegra("Não foi cancelar o perfil!");


            return perfilDb;
        }

        public Perfil ObterPorID(int perfilID)
        {
            var perfilDb = repository.Obter(x => x.PerfilID == perfilID);

            if (perfilDb == null)
            {
                perfilDb = new Perfil();
                perfilDb.AdicionarQuebraDeRegra($"Não foi possível obter o perfil!");
            }

            return perfilDb;
        }
    }
}
