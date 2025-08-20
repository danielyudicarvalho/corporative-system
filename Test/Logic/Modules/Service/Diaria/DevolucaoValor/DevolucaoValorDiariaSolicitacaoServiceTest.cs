namespace Test.Logic.Modules.Service.Diaria.DevolucaoValor
{
    using Builders.Cadastro.Arquivo.Documento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using global::Domain.Logic.Interfaces.Service.Modules.Diaria;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.Diaria.DevolucaoValor;
    using Moq;

    public partial class DevolucaoValorDiariaSolicitacaoServiceTest : BaseServiceTest
    {
        private readonly Mock<IDiariaSolicitacaoRepository> _repository;
        private readonly Mock<IDiariaMotivoRepository> _motivoRepository;
        private readonly Mock<IAnexoService> _anexoService;
        private readonly Mock<IDocumentoService> _documentoService;
        private readonly Mock<IDocumentoProcessoAdministrativoService> _documentoProcessoAdministrativoService;
        private readonly IDiariaDevolucaoSolicitacaoService _service;

        public DevolucaoValorDiariaSolicitacaoServiceTest()
        {
            _repository = new Mock<IDiariaSolicitacaoRepository>();
            _motivoRepository = new Mock<IDiariaMotivoRepository>();
            _anexoService = new Mock<IAnexoService>();
            _documentoService = new Mock<IDocumentoService>();
            _documentoProcessoAdministrativoService = new Mock<IDocumentoProcessoAdministrativoService>();

            ConfigurarMock();

            _service = new DiariaDevolucaoSolicitacaoService(_repository.Object, _motivoRepository.Object, _anexoService.Object, _documentoProcessoAdministrativoService.Object, _documentoService.Object);
        }

        private void ConfigurarMock()
        {
            var documento = DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .ComTipoDocumentoAutomatico(ETipoDocumentoAutomatico.Processo_Administrativo)
                .Criar();
            _repository.Setup(x => x.Atualizar(It.IsAny<DiariaSolicitacao>())).Returns(true);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(documento);
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumentoExistente(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo());
        }
    }
}