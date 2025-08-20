namespace Domain.Logic.Services.Diaria.Reembolso
{
    using Architecture;
    using Entities.Diaria.Solicitacao;
    using Interfaces.Repository.Modules.Diaria;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Cadastro.Arquivo;
    using Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Interfaces.Service.Modules.Diaria;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System;

    public partial class DiariaReembolsoService : BaseService<DiariaSolicitacao>, IDiariaReembolsoService
    {
        private new readonly IDiariaSolicitacaoRepository _repository;
        private readonly IAnexoService _anexoService;
        private readonly IProtocoloService _protocoloService;
        private readonly IDiariaMotivoRepository _motivoRepository;
        private readonly IDiariaAutorizadorService _diariaAutorizadorService;
        private readonly IDiariaReembolsoRepository _reembolsoRepository;
        private readonly IDocumentoService _documentoService;
        private readonly IDocumentoProcessoAdministrativoService _documentoProcessoAdmService;

        public DiariaReembolsoService(IDiariaSolicitacaoRepository repository, IAnexoService anexoService, IProtocoloService protocoloService, IDiariaMotivoRepository motivoRepository,
            IDiariaAutorizadorService diariaAutorizadorService, IDiariaReembolsoRepository reembolsoRepository, IDocumentoService documentoService,
            IDocumentoProcessoAdministrativoService documentoProcessoAdmService) : base(repository)
        {
            _repository = repository;
            _anexoService = anexoService;
            _protocoloService = protocoloService;
            _motivoRepository = motivoRepository;
            _diariaAutorizadorService = diariaAutorizadorService;
            _reembolsoRepository = reembolsoRepository;
            _documentoService = documentoService;
            _documentoProcessoAdmService = documentoProcessoAdmService;
        }

        private DiariaSolicitacao ObterPorGuid(Guid codigo)
        {
            var solicitacao = _repository.ObterPorGuid(codigo);
            if (solicitacao != null) return solicitacao;

            solicitacao = new DiariaSolicitacao();
            solicitacao.AdicionarQuebraDeRegra("Solicitação não encontrada!");
            return solicitacao;
        }
    }
}