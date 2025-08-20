namespace Domain.Logic.Services.Postagem
{
    using Architecture;
    using Entities.Postagem;
    using Interfaces.Repository.Modules.Cadastro.Correios;
    using Interfaces.Repository.Modules.Cadastro.Postagem;
    using Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Interfaces.Service.Modules.Postagem;

    public partial class ControlePostagemService : BaseService<ControlePostagem>, IControlePostagemService
    {
        private new readonly IControlePostagemRepository _repository;
        private readonly IAnexoService _anexoService;
        private readonly IMotivoDevolucaoArRepository _motivoDevolucaoArRepository;

        public ControlePostagemService(IControlePostagemRepository repository, IAnexoService anexoService, IMotivoDevolucaoArRepository motivoDevolucaoArRepository) : base(repository)
        {
            _repository = repository;
            _anexoService = anexoService;
            _motivoDevolucaoArRepository = motivoDevolucaoArRepository;
        }

        private ControlePostagem ObterPorID(int controlePostagemID)
        {
            var controlePostagem = _repository.ObterPorID(controlePostagemID);
            if (controlePostagem != null) return controlePostagem;

            controlePostagem = new ControlePostagem();
            controlePostagem.AdicionarQuebraDeRegra("Controle de Postagem não encontrado!");
            return controlePostagem;
        }
    }
}