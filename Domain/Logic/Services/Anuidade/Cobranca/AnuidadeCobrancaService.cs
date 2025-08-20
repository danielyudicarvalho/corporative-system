namespace Domain.Logic.Services.Anuidade.Cobranca
{
    using System.Transactions;
    using Architecture;
    using Entities.Anuidade.Cobranca;
    using Entities.Autenticacao;
    using Interfaces.Repository.Modules.Anuidade.Cobranca;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Interfaces.Service.Modules.Anuidade.Cobranca;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Processo.Administrativo;
    public partial class AnuidadeCobrancaService : BaseService<AnuidadeCobranca>, IAnuidadeCobrancaService
    {
        private new readonly IAnuidadeCobrancaRepository _repository;
        private readonly IEmpresaSistemaRepository _empresaSistemaRepository;
        private readonly IProfissionalSistemaRepository _profissionalSistemaRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly INovoProcessoAdministrativoService _novoProcessoAdministrativoService;
        private readonly IDocumentoProcessoAdministrativoService _documentoProcessoAdministrativoService;
        private readonly IMensagemPadraoService _mensagemPadraoService;
        private readonly IProtocoloService _protocoloService;
        private readonly IArquivarDesarquivarProcessoAdministrativoService _arquivarDesarquivarProcessoAdministrativoService;
        private readonly ITramitarProcessoAdministrativoService _tramitarProcessoAdmService;
        private readonly IReceberProcessoAdministrativoService _receberProcessoAdministrativoService;

        public AnuidadeCobrancaService(IAnuidadeCobrancaRepository repository, IEmpresaSistemaRepository empresaSistemaRepository, IProfissionalSistemaRepository profissionalSistemaRepository,
            IUsuarioRepository usuarioRepository, IMensagemPadraoService mensagemPadraoService, INovoProcessoAdministrativoService novoProcessoAdministrativoService,
            IDocumentoProcessoAdministrativoService documentoProcessoAdministrativoService, IProtocoloService protocoloService, IArquivarDesarquivarProcessoAdministrativoService arquivarDesarquivarProcessoAdministrativoService, ITramitarProcessoAdministrativoService tramitarProcessoAdmService, IReceberProcessoAdministrativoService receberProcessoAdministrativoService) : base(repository)
        {
            _repository = repository;
            _empresaSistemaRepository = empresaSistemaRepository;
            _profissionalSistemaRepository = profissionalSistemaRepository;
            _usuarioRepository = usuarioRepository;
            _mensagemPadraoService = mensagemPadraoService;
            _novoProcessoAdministrativoService = novoProcessoAdministrativoService;
            _documentoProcessoAdministrativoService = documentoProcessoAdministrativoService;
            _protocoloService = protocoloService;
            _arquivarDesarquivarProcessoAdministrativoService = arquivarDesarquivarProcessoAdministrativoService;
            _tramitarProcessoAdmService = tramitarProcessoAdmService;
            _receberProcessoAdministrativoService = receberProcessoAdministrativoService;
        }

        public AnuidadeCobranca ObterPorIDVerificandoSePodeAcessarInformacao(int anuidadeCobrancaID, UsuarioLogado usuarioLogado)
        {
            var anuidadeCobranca = ObterPorID(anuidadeCobrancaID);
            if (anuidadeCobranca.EhValido)
                anuidadeCobranca.VerificaSePodeAcessarInformacao(usuarioLogado, anuidadeCobranca.PessoaIDProfissionalEmpresa);

            return anuidadeCobranca;
        }

        public AnuidadeCobranca EncaminharParaDivida(int anuidadeCobrancaID, UsuarioLogado usuarioLogado)
        {
            var anuidadeCobranca = ObterPorID(anuidadeCobrancaID);
            if (!anuidadeCobranca.EhValido) return anuidadeCobranca;

            anuidadeCobranca.VerificaSePodeEncaminharParaDividaAtiva(usuarioLogado);

            if (!anuidadeCobranca.EhValido) return anuidadeCobranca;

            using (var transacao = new TransactionScope())
            {
                anuidadeCobranca.EncaminharParaDivida(usuarioLogado);
                if (!anuidadeCobranca.EhValido) return anuidadeCobranca;

                TramitarProcessoAdm(anuidadeCobranca, usuarioLogado);
                
                if (!anuidadeCobranca.EhValido) return anuidadeCobranca;


                if (_repository.Atualizar(anuidadeCobranca))
                {
                    anuidadeCobranca.AdicionarMensagemDeSucesso("Cobrança encaminhada com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    anuidadeCobranca.AdicionarQuebraDeRegra("Não foi possível encaminhar a anuidade para dívida ativa!");
                    transacao.Dispose();
                }
            }

            return anuidadeCobranca;
        }

        private AnuidadeCobranca ObterPorID(int anuidadeCobrancaID)
        {
            var anuidadeCobranca = _repository.ObterPorID(anuidadeCobrancaID);
            if (anuidadeCobranca != null) return anuidadeCobranca;

            anuidadeCobranca = new AnuidadeCobranca();
            anuidadeCobranca.AdicionarQuebraDeRegra("Não foi possível localizar a cobrança!");
            return anuidadeCobranca;
        }
    }
}