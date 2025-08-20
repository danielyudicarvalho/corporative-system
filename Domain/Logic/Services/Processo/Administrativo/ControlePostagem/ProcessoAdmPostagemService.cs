namespace Domain.Logic.Services.Processo.Administrativo.ControlePostagem
{
    using Architecture;
    using Entities.Processo.Administrativo.Documento;
    using Entities.Processo.Administrativo.Postagem;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.Cadastro.Correios;
    using Interfaces.Repository.Modules.Cadastro.Postagem;
    using Interfaces.Repository.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.Cadastro.Arquivo;
    using Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.Processo.Administrativo.ControlePostagem;
    using System.Linq;

    public partial class ProcessoAdmPostagemService : BaseService<ProcessoAdmPostagem>, IProcessoAdmPostagemService
    {
        private new readonly IProcessoAdmPostagemRepository _repository;
        private readonly IProcessoAdmInteressadoRepository _processoAdmInteressadoRepository;
        private readonly IPessoaRepository _pessoaRepository;
        private readonly IDocumentoProcessoAdministrativoService _documentoProcessoAdministrativoService;
        private readonly IDocumentoService _documentoService;
        private readonly IControlePostagemRepository _controlePostagemRepository;
        private readonly IConvenioCorreiosRepository _convenioCorreiosRepository;
        private readonly IMotivoDevolucaoArRepository _motivoDevolucaoArRepository;
        private readonly IAnexoService _anexoService;

        public ProcessoAdmPostagemService(IProcessoAdmPostagemRepository repository, IProcessoAdmInteressadoRepository processoAdmInteressadoRepository, IPessoaRepository pessoaRepository,
            IDocumentoProcessoAdministrativoService documentoProcessoAdministrativoService, IDocumentoService documentoService, IControlePostagemRepository controlePostagemRepository,
            IConvenioCorreiosRepository convenioCorreiosRepository, IMotivoDevolucaoArRepository motivoDevolucaoArRepository, IAnexoService anexoService) : base(repository)
        {
            _repository = repository;
            _processoAdmInteressadoRepository = processoAdmInteressadoRepository;
            _pessoaRepository = pessoaRepository;
            _documentoProcessoAdministrativoService = documentoProcessoAdministrativoService;
            _documentoService = documentoService;
            _controlePostagemRepository = controlePostagemRepository;
            _convenioCorreiosRepository = convenioCorreiosRepository;
            _motivoDevolucaoArRepository = motivoDevolucaoArRepository;
            _anexoService = anexoService;
        }

        protected ProcessoAdmPostagem ObterPostagem(int processoAdmPostagemID)
        {
            var processoAdmPostagem = _repository.ObterPorID(processoAdmPostagemID);
            if (processoAdmPostagem != null) return processoAdmPostagem;

            processoAdmPostagem = new ProcessoAdmPostagem();
            processoAdmPostagem.AdicionarQuebraDeRegra("Não foi possível obter o vínculo de postagem!");
            return processoAdmPostagem;
        }

        public ProcessoAdmPostagem ObterParaVisualizar(int processoAdmPostagemID)
        {
            var processoAdmPostagem = ObterPostagem(processoAdmPostagemID);
            if (!processoAdmPostagem.EhValido) return processoAdmPostagem;

            foreach (var controlePostagem in processoAdmPostagem.ControleDePostagens.Where(p => p.ProcessoAdmDocumentoID.HasValue))
                controlePostagem.Anexos = _anexoService.ObterAtivosPorChaveENomeTabela(controlePostagem.ProcessoAdmDocumentoID.Value, typeof(ProcessoAdmDocumento).FullName).ToList();

            if (processoAdmPostagem.UltimoControlePostagem?.ProcessoAdmDocumentoID != null)
                processoAdmPostagem.UltimoControlePostagem.Anexos.AddRange(_anexoService.ObterAtivosPorChaveENomeTabela(processoAdmPostagem.UltimoControlePostagem.ProcessoAdmDocumentoID.Value, typeof(ProcessoAdmDocumento).FullName).ToList());

            if (processoAdmPostagem.UltimoControlePostagem?.ProcessoAdmDocumentoDevolucaoARRecebidoID != null)
                processoAdmPostagem.UltimoControlePostagem.Anexos.AddRange(_anexoService.ObterAtivosPorChaveENomeTabela(processoAdmPostagem.UltimoControlePostagem.ProcessoAdmDocumentoDevolucaoARRecebidoID.Value, typeof(ProcessoAdmDocumento).FullName).ToList());

            return processoAdmPostagem;
        }
    }
}