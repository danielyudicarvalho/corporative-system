namespace Domain.Logic.Services.Receiturario.Bloco
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Receituario;
    using Interfaces.Repository.Modules.Art;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Repository.Modules.Receiturario;
    using Interfaces.Service.Modules.Receiturario;

    public partial class BlocoReceitaAgronomicaService : BaseService<BlocoReceitaAgronomica>, IBlocoReceitaAgronomicaService
    {
        private new readonly IBlocoReceitaAgronomicaRepository _repository;
        private readonly IArtRepository _artRepository;
        private readonly IProfissionalSistemaRepository _profissionalSistemaRepository;
        private readonly INumeroBlocoReceitaAgronomicaRepository _numeroBlocoReceitaAgronomicaRepository;

        public BlocoReceitaAgronomicaService(IBlocoReceitaAgronomicaRepository repository, IArtRepository artRepository, IProfissionalSistemaRepository profissionalSistemaRepository,
            INumeroBlocoReceitaAgronomicaRepository numeroBlocoReceitaAgronomicaRepository) : base(repository)
        {
            _repository = repository;
            _artRepository = artRepository;
            _profissionalSistemaRepository = profissionalSistemaRepository;
            _numeroBlocoReceitaAgronomicaRepository = numeroBlocoReceitaAgronomicaRepository;
        }

        public BlocoReceitaAgronomica ObterParaVisualizar(int blocoReceitaAgronomicaID, UsuarioLogado usuarioLogado)
        {
            var bloco = ObterPorID(blocoReceitaAgronomicaID);
            if (!bloco.EhValido) return bloco;

            bloco.VerificaSePodeAcessarInformacao(usuarioLogado, bloco.ProfissionalID);
            return bloco;
        }

        private BlocoReceitaAgronomica ObterPorID(int blocoReceitaAgronomicaID)
        {
            var bloco = _repository.ObterPorID(blocoReceitaAgronomicaID);
            if (bloco != null) return bloco;

            bloco = new BlocoReceitaAgronomica();
            bloco.AdicionarQuebraDeRegra("Não foi possível obter o bloco de receita!");
            return bloco;
        }
    }
}