namespace Test.Logic.Modules.Service.Diaria.Prestacao
{
    using global::Domain.Logic.Interfaces.Infra.Architecture;
    using global::Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using global::Domain.Logic.Interfaces.Service.Modules.Diaria;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.Diaria.Prestacao;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using Test.Logic.Builders.Processo.Administrativo;
    using Test.Logic.Builders.Cadastro.Arquivo;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;

    [TestFixture]
    public partial class PrestacaoContaDiariaTest : BaseServiceTest
    {
        private readonly Mock<IDiariaSolicitacaoRepository> _repository;
        private readonly Mock<IDiariaMotivoRepository> _motivoRepository;
        private readonly Mock<INotificacaoService> notificacaoService;
        private readonly Mock<IEnviarEmail> enviarEmail;
        private readonly Mock<IMensagemPadraoService> mensagemPadraoService;
        private readonly Mock<IProtocoloService> protocoloService;
        private readonly Mock<IDocumentoProcessoAdministrativoService> documentoProcessoAdmService;
        private readonly Mock<IDocumentoService> documentoService;
        private readonly Mock<IUsuarioRepository> usuarioRepository;
        private readonly IPrestacaoContaDiariaService _service;


        private readonly Anexo anexoRelatorio = AnexoBuilder.CriarUmNovoAnexo()
            .ComNomeArquivo("Relatório viagem")
            .ComArquivo(new byte[9])
            .Criar();

        private readonly string nomeBanco = "bdTeste";
        public PrestacaoContaDiariaTest()
        {
            _repository = new Mock<IDiariaSolicitacaoRepository>();
            var anexoService = new Mock<IAnexoService>();
            _motivoRepository = new Mock<IDiariaMotivoRepository>();
            notificacaoService = new Mock<INotificacaoService>();
            enviarEmail = new Mock<IEnviarEmail>();
            mensagemPadraoService = new Mock<IMensagemPadraoService>();
            protocoloService = new Mock<IProtocoloService>();
            usuarioRepository = new Mock<IUsuarioRepository>();
            documentoProcessoAdmService = new Mock<IDocumentoProcessoAdministrativoService>();
            documentoService = new Mock<IDocumentoService>();

            documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento());

            documentoProcessoAdmService.Setup(x=>x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(),It.IsAny<string>(),It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo().Criar);
            documentoProcessoAdmService.Setup(x => x.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo().Criar);
            
            _repository.Setup(x => x.Atualizar(It.IsAny<DiariaSolicitacao>())).Returns(true);
            anexoService.Setup(x => x.Inserir(It.IsAny<List<Anexo>>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(new Anexo { EhValido = true });

            _service = new PrestacaoContaDiariaService(_repository.Object,notificacaoService.Object,
                mensagemPadraoService.Object,
                enviarEmail.Object,
                anexoService.Object, 
                _motivoRepository.Object,
                protocoloService.Object,
                documentoProcessoAdmService.Object,
                documentoService.Object,
                usuarioRepository.Object);
        }
    }
}