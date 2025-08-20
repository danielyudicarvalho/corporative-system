namespace Domain.Logic.Services.DividaAtiva.Administrativa
{
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Repository.Modules.Processo;
    using Interfaces.Service.Modules.DividaAtiva;
    using Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.Processo.AutoInfracao;

    public partial class DividaAtivaAdmService : BaseDividaAtivaService, IDividaAtivaAdmService
    {
        private readonly IArquivarDesarquivarProcessoAdministrativoService _arquivarDesarquivarProcessoAdministrativoService;
        private readonly IAndamentoProcessoAdministrativoService _andamentoProcessoAdministrativoService;
        private readonly IProcessoAutoInfracaoService _processoAutoInfracaoService;
        private readonly IProcessoMotivoRepository _processoMotivoRepository;
        private readonly IDocumentoProcessoAdministrativoService _documentoProcessoAdministrativoService;

        public DividaAtivaAdmService(IDividaAtivaRepository repository, IDividaAtivaMemoriaCalculoService dividaAtivaMemoriaCalculoService, IArquivarDesarquivarProcessoAdministrativoService arquivarDesarquivarProcessoAdministrativoService,
            IProcessoMotivoRepository processoMotivoRepository, IAndamentoProcessoAdministrativoService andamentoProcessoAdministrativoService, IProcessoAutoInfracaoService processoAutoInfracaoService,
            IDocumentoProcessoAdministrativoService documentoProcessoAdministrativoService) : base(repository, dividaAtivaMemoriaCalculoService)
        {
            _arquivarDesarquivarProcessoAdministrativoService = arquivarDesarquivarProcessoAdministrativoService;
            _processoMotivoRepository = processoMotivoRepository;
            _andamentoProcessoAdministrativoService = andamentoProcessoAdministrativoService;
            _processoAutoInfracaoService = processoAutoInfracaoService;
            _documentoProcessoAdministrativoService = documentoProcessoAdministrativoService;
        }

        public DividaAtiva ObterParaVisualizarVerificandoSePodeAcessarInformacao(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.VerificaSePodeAcessarInformacao(usuarioLogado, dividaAtiva.ObterInteressado()?.PessoaID ?? 0);
            return dividaAtiva;
        }
    }
}