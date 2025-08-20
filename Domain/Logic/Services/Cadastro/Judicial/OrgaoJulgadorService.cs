namespace Domain.Logic.Services.Cadastro.Judicial
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Judicial;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Judicial;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Judicial;

    public class OrgaoJulgadorService : BaseService<OrgaoJulgador>, IOrgaoJulgadorService
    {
        private readonly IOrgaoJulgadorRepository repository;

        public OrgaoJulgadorService(IOrgaoJulgadorRepository repository) : base(repository)
        {
            this.repository = repository;
        }
        public OrgaoJulgador Inserir(OrgaoJulgador orgaoJulgador, UsuarioLogado usuarioLogado)
        {
            orgaoJulgador = orgaoJulgador ?? new OrgaoJulgador();

            if (repository.ExisteAtivoPorDescricao(orgaoJulgador.Descricao))
            {
                orgaoJulgador.AdicionarQuebraDeRegra($"Foro {orgaoJulgador.Descricao} já foi casatrado!");
                return orgaoJulgador;
            }

            var novoOrgao = new OrgaoJulgador(orgaoJulgador.Descricao,usuarioLogado.UsuarioID);

            if(!novoOrgao.EstadoValido())
                return novoOrgao;

            if(repository.Inserir(novoOrgao))
                novoOrgao.AdicionarMensagem("Foro cadastrado com sucesso!", ETipoMensagem.SUCESSO);
            else
                novoOrgao.AdicionarQuebraDeRegra("Não foi possível cadastrar o foro!");

            return novoOrgao;
        }

        public OrgaoJulgador Cancelar(int orgaoJulgadorID, UsuarioLogado usuarioLogado)
        {
            var  orgaoJulgador = ObterPorID(orgaoJulgadorID);

            if (!orgaoJulgador.EhValido) return orgaoJulgador;

            orgaoJulgador.Cancelar(usuarioLogado.UsuarioID);

            if(orgaoJulgador.EhValido && repository.Atualizar(orgaoJulgador))
                orgaoJulgador.AdicionarMensagem("Foro cancelado com sucesso!", ETipoMensagem.SUCESSO);
            else
                orgaoJulgador.AdicionarQuebraDeRegra("Não foi possível cancelar o foro!");

            return orgaoJulgador;
        }

        private OrgaoJulgador ObterPorID(int orgaoJulgadorID)
        {
            var orgaoJulgador = repository.ObterPorID(orgaoJulgadorID);

            if (orgaoJulgador == null)
            {
                orgaoJulgador = new OrgaoJulgador();
                orgaoJulgador.AdicionarQuebraDeRegra("Foro não encontrado!");
            }

            return orgaoJulgador;
        }
    }
}
