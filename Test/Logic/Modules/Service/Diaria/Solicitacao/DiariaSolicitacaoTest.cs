namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Cadastro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.Municipio;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using global::Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using global::Domain.Logic.Interfaces.Repository.Modules.Reuniao.Agenda;
    using global::Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using global::Domain.Logic.Interfaces.Service.Modules.Diaria;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.Diaria.Solicitacao;
    using Moq;
    using System.Collections.Generic;
    using static System.DateTime;

    public partial class DiariaSolicitacaoServiceTest
    {
        private readonly UsuarioLogado _usuarioLogado;
        private readonly IDiariaSolicitacaoService _service;
        private readonly Mock<IDiariaSolicitacaoRepository> _repository;
        private readonly Mock<IPessoaFisicaRepository> _pessoaFisicaRepository;
        private readonly Mock<IProtocoloService> _protocoloService;
        private readonly Mock<IDiariaDeslocamentoTerrestreRepository> _deslocamentoTerrestreRepository;
        private readonly Mock<IAnexoService> _anexoService;
        private readonly Mock<IFeriadoRepository> _feriadoRepository;
        private readonly Mock<IConfiguracaoModuloRepository> _configuracaoModuloRepository;
        private readonly Mock<IDiariaEspeciePagamentoRepository> _especiePagamentoRepository;
        private readonly Mock<IDiariaAlcadaAprovacaoRepository> _alcadaAprovacaoRepository;
        private readonly Mock<INotificacaoService> _notificacaoService;
        private readonly Mock<IUsuarioRepository> _usuarioRepository;
        private readonly Mock<IMensagemPadraoService> _mensagemPadraoService;
        private readonly Mock<IDiariaMotivoRepository> _motivoRepository;
        private readonly Mock<IDiariaAutorizadorService> _diariaAutorizadorService;
        private readonly Mock<IAgendaReuniaoRepository> _agendaReuniaoRepository;
        private readonly Mock<IMunicipioRepository> _municipioRepository;
        private readonly Mock<IDocumentoProcessoAdministrativoService> _documentoProcessoAdministrativoService;
        private readonly Mock<IDocumentoService> _documentoService;

        public DiariaSolicitacaoServiceTest()
        {
            _usuarioLogado = new UsuarioLogado
            {
                CPF = "99999999999",
                Email = "teste@teste.com.br",
                Nome = "Teste",
                GrupoAcessoID = (int)EGrupoAcesso.CREA,
                UsuarioID = 10,
                PessoaID = 10,
                PessoaAreas = new List<PessoaArea> { new PessoaArea { PessoaID = 10, AreaID = (int)EArea.SETOR_DE_DESENVOLVIMENTO_DE_SISTEMAS, CargoID = (int)ECargo.PROGRAMADOR } }
            };
            _repository = new Mock<IDiariaSolicitacaoRepository>();
            _pessoaFisicaRepository = new Mock<IPessoaFisicaRepository>();
            _protocoloService = new Mock<IProtocoloService>();
            _deslocamentoTerrestreRepository = new Mock<IDiariaDeslocamentoTerrestreRepository>();
            _anexoService = new Mock<IAnexoService>();
            _feriadoRepository = new Mock<IFeriadoRepository>();
            _configuracaoModuloRepository = new Mock<IConfiguracaoModuloRepository>();
            _especiePagamentoRepository = new Mock<IDiariaEspeciePagamentoRepository>();
            _alcadaAprovacaoRepository = new Mock<IDiariaAlcadaAprovacaoRepository>();
            _notificacaoService = new Mock<INotificacaoService>();
            _usuarioRepository = new Mock<IUsuarioRepository>();
            _mensagemPadraoService = new Mock<IMensagemPadraoService>();
            _motivoRepository = new Mock<IDiariaMotivoRepository>();
            _diariaAutorizadorService = new Mock<IDiariaAutorizadorService>();
            _agendaReuniaoRepository = new Mock<IAgendaReuniaoRepository>();
            _municipioRepository = new Mock<IMunicipioRepository>();
            _documentoProcessoAdministrativoService = new Mock<IDocumentoProcessoAdministrativoService>();
            _documentoService = new Mock<IDocumentoService>();
            ConfigurarMock();

            _service = new DiariaSolicitacaoService(_repository.Object, _pessoaFisicaRepository.Object, _protocoloService.Object, _deslocamentoTerrestreRepository.Object, _anexoService.Object,
                _feriadoRepository.Object, _configuracaoModuloRepository.Object, _especiePagamentoRepository.Object, _alcadaAprovacaoRepository.Object, _notificacaoService.Object,
                _usuarioRepository.Object, _mensagemPadraoService.Object, _motivoRepository.Object, _diariaAutorizadorService.Object, _agendaReuniaoRepository.Object, _municipioRepository.Object,
                _documentoProcessoAdministrativoService.Object, _documentoService.Object);
        }

        private void ConfigurarMock()
        {
            _protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(Protocolo());
            _repository.Setup(_ => _.Inserir(It.IsAny<DiariaSolicitacao>())).Returns(true);
            _repository.Setup(_ => _.Atualizar(It.IsAny<DiariaSolicitacao>())).Returns(true);
        }
        private Protocolo Protocolo()
        {
            return ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo($"{Today.Year}123456")
                .ComProtocoloID(10)
                .ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária)
                .Criar();
        }
    }
}