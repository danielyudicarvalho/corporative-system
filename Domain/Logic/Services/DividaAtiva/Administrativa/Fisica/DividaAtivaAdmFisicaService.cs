namespace Domain.Logic.Services.DividaAtiva.Administrativa.Fisica
{
    using ConstantTypes;
    using Entities.DividaAtiva;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Repository.Modules.Processo.AutoInfracao;
    using Interfaces.Service.Modules.Anuidade.Empresa;
    using Interfaces.Service.Modules.Anuidade.Profissional;
    using Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using Interfaces.Service.Modules.Financeiro;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.Processo.Administrativo.ControlePostagem;

    public partial class DividaAtivaAdmFisicaService : BaseDividaAtivaAdmService, IDividaAtivaAdmFisicaService
    {
        private readonly INovoProcessoAdministrativoService _novoProcessoAdministrativoService;
        private readonly IPessoaRepository _pessoaRepository;
        private readonly ICriterioCobrancaRepository _criterioCobrancaRepository;
        private readonly IProfissionalSistemaRepository _profissionalSistemaRepository;
        private readonly IEmpresaSistemaRepository _empresaSistemaRepository;
        private readonly ITituloFinanceiroRepository _tituloFinanceiroRepository;
        private readonly IGeraAnuidadeProfissionalService _geraAnuidadeProfissionalService;
        private readonly IGeraAnuidadeEmpresaService _geraAnuidadeEmpresaService;
        private readonly IGerarProcessoDividaAtivaAnuidadeService _gerarProcessoDividaAtivaAnuidadeService;
        private readonly IProcessoAdmPostagemService _processoAdmPostagemService;
        private readonly IProcessoAIInstanciaJulgadoraRepository _processoAIInstanciaJulgadoraRepository;

        public DividaAtivaAdmFisicaService(IDividaAtivaRepository repository,
            INovoProcessoAdministrativoService novoProcessoAdministrativoService,
            IPessoaRepository pessoaRepository,
            IINPCService inpcService,
            ICriterioCobrancaRepository criterioCobrancaRepository,
            IFeriadoRepository feriadoRepository,
            IProfissionalSistemaRepository profissionalSistemaRepository,
            IEmpresaSistemaRepository empresaSistemaRepository,
            ITituloFinanceiroRepository tituloFinanceiroRepository,
            IGeraAnuidadeProfissionalService geraAnuidadeProfissionalService,
            IGeraAnuidadeEmpresaService geraAnuidadeEmpresaService,
            IGerarProcessoDividaAtivaAnuidadeService gerarProcessoDividaAtivaAnuidadeService,
            IProcessoAdmPostagemService processoAdmPostagemService,
            IProcessoAIInstanciaJulgadoraRepository processoAIInstanciaJulgadoraRepository,
            IRestricaoRepository restricaoRepository,
            ICalculoDataTermoInicialDividaAtivaAIService calculoDataTermoInicialDividaAtivaAIService)
            : base(repository, feriadoRepository, inpcService, restricaoRepository, calculoDataTermoInicialDividaAtivaAIService)
        {
            _novoProcessoAdministrativoService = novoProcessoAdministrativoService;
            _pessoaRepository = pessoaRepository;
            _criterioCobrancaRepository = criterioCobrancaRepository;
            _profissionalSistemaRepository = profissionalSistemaRepository;
            _empresaSistemaRepository = empresaSistemaRepository;
            _tituloFinanceiroRepository = tituloFinanceiroRepository;
            _gerarProcessoDividaAtivaAnuidadeService = gerarProcessoDividaAtivaAnuidadeService;
            _geraAnuidadeProfissionalService = geraAnuidadeProfissionalService;
            _geraAnuidadeEmpresaService = geraAnuidadeEmpresaService;
            _processoAdmPostagemService = processoAdmPostagemService;
            _processoAIInstanciaJulgadoraRepository = processoAIInstanciaJulgadoraRepository;
        }

        protected new DividaAtiva ObterPorID(int dividaAtivaID)
        {
            var dividaAtiva = _repository.ObterPorIDComSituacaoPreCadastro(dividaAtivaID);
            if (dividaAtiva != null) return dividaAtiva;

            dividaAtiva = new DividaAtiva();
            dividaAtiva.AdicionarQuebraDeRegra("Não foi possível obter a Dívida Ativa");
            return dividaAtiva;
        }

        public DividaAtiva ObterParaInformarDadosDosPassosMaioresQue2(int dividaAtivaID)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.VerificaSePreencheuDadosInformacaoProcessoESeProcessoEstaComoPreCadastro();
            return dividaAtiva;
        }

        public DividaAtiva ObterParaInformarDadosPasso1Ou2(int dividaAtivaID)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.VerificaSeEstaComSituacao(ESituacaoDividaAtiva.PRÉ_CADASTRO);
            return dividaAtiva;
        }
    }
}