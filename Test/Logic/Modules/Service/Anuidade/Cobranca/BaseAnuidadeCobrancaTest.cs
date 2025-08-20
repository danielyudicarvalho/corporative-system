namespace Test.Logic.Modules.Service.Anuidade.Cobranca
{
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Anuidade.Cobranca;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Poco.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Repository.Modules.Anuidade.Cobranca;
    using global::Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade.Cobranca;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.Anuidade.Cobranca;
    using Moq;
    using System.Collections.Generic;

    public class BaseAnuidadeCobrancaTest : BaseServiceTest
    {
        protected readonly Mock<IAnuidadeCobrancaRepository> _repository;
        protected readonly Mock<IEmpresaSistemaRepository> _empresaSistemaRepository;
        protected readonly Mock<IProfissionalSistemaRepository> _profissionalSistemaRepository;
        protected readonly Mock<IUsuarioRepository> _usuarioRepository;
        protected readonly Mock<IMensagemPadraoService> _mensagemPadraoService;
        protected readonly Mock<INovoProcessoAdministrativoService> _novoProcessoAdministrativoService;
        protected readonly Mock<IDocumentoProcessoAdministrativoService> _documentoProcessoAdministrativoService;
        protected readonly Mock<IProtocoloService> _protocoloService;
        protected readonly Mock<IArquivarDesarquivarProcessoAdministrativoService> _arquivarDesarquivarProcessoAdministrativoService;
        protected readonly Mock<ITramitarProcessoAdministrativoService> _tramitarProcessoAdmService;
        protected readonly Mock<IReceberProcessoAdministrativoService> _receberProcessoAdmService;
        protected readonly IAnuidadeCobrancaService _service;

        public BaseAnuidadeCobrancaTest()
        {
            _usuarioLogado.PessoaAreas.Add(new PessoaArea { AreaID = (int)EArea.ÁREA_DE_REGISTRO_E_CADASTRO, PessoaID = 36 });

            _receberProcessoAdmService = new Mock<IReceberProcessoAdministrativoService>();
            _repository = new Mock<IAnuidadeCobrancaRepository>();
            _empresaSistemaRepository = new Mock<IEmpresaSistemaRepository>();
            _profissionalSistemaRepository = new Mock<IProfissionalSistemaRepository>();
            _usuarioRepository = new Mock<IUsuarioRepository>();
            _mensagemPadraoService = new Mock<IMensagemPadraoService>();
            _novoProcessoAdministrativoService = new Mock<INovoProcessoAdministrativoService>();
            _documentoProcessoAdministrativoService = new Mock<IDocumentoProcessoAdministrativoService>();
            _protocoloService = new Mock<IProtocoloService>();
            _arquivarDesarquivarProcessoAdministrativoService = new Mock<IArquivarDesarquivarProcessoAdministrativoService>();
            _tramitarProcessoAdmService = new Mock<ITramitarProcessoAdministrativoService>();

            _repository.Setup(x => x.Inserir(It.IsAny<List<AnuidadeCobranca>>())).Returns(true);
            _repository.Setup(x => x.Inserir(It.IsAny<AnuidadeCobranca>())).Returns(true);
            _repository.Setup(x => x.Atualizar(It.IsAny<AnuidadeCobranca>())).Returns(true);
            _tramitarProcessoAdmService.Setup(x => x.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo());
            _novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo { EhValido = true });

            _service = new AnuidadeCobrancaService(_repository.Object, _empresaSistemaRepository.Object, _profissionalSistemaRepository.Object, _usuarioRepository.Object, _mensagemPadraoService.Object, _novoProcessoAdministrativoService.Object, _documentoProcessoAdministrativoService.Object, _protocoloService.Object, _arquivarDesarquivarProcessoAdministrativoService.Object, _tramitarProcessoAdmService.Object, _receberProcessoAdmService.Object);
        }
    }
}