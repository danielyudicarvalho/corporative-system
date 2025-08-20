namespace Test.Logic.Modules.Service.Processo.Atendimento
{
    using global::Domain.Logic.Interfaces.Repository.Modules.Atendimento.Processo;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Anexo;
    using global::Domain.Logic.Interfaces.Service.Modules.Atendimento.Processo;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.Atendimento.Processo;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Atendimento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using Test.Logic.Builders.Cadastro.Arquivo.Documento;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public partial class ProcessoAtendimentoTest
    {
        private readonly Mock<IProcessoAtendimentoRepository> repository;
        private readonly Mock<IAnexoService> anexoService;
        private readonly Mock<INovoProcessoAdministrativoService> processoAdmService;
        private readonly Mock<IDocumentoProcessoAdministrativoService> documentoProcessoAdmService;
        private readonly Mock<IDocumentoService> documentoService;
        private readonly Mock<ISumarioAnexoRepository> sumarioAnexoRepository;

        private UsuarioLogado usuarioLogado = new UsuarioLogado {UsuarioID = 99};

        private readonly IProcessoAtendimentoService service;

        public ProcessoAtendimentoTest()
        {
            repository = new Mock<IProcessoAtendimentoRepository>();
            anexoService = new Mock<IAnexoService>();
            processoAdmService = new Mock<INovoProcessoAdministrativoService>();
            documentoProcessoAdmService = new Mock<IDocumentoProcessoAdministrativoService>();
            documentoService = new Mock<IDocumentoService>();
            sumarioAnexoRepository = new Mock<ISumarioAnexoRepository>();



            documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(1).ComDescricao("TESTE").ComSituacao(ESituacaoDocumento.ATIVO).Criar());


            repository.Setup(x => x.Atualizar(It.IsAny<Processo>()))
                .Returns(true);

            service = new ProcessoAtendimentoService(repository.Object, anexoService.Object, processoAdmService.Object, documentoProcessoAdmService.Object, documentoService.Object, sumarioAnexoRepository.Object);
        }
    }
}
