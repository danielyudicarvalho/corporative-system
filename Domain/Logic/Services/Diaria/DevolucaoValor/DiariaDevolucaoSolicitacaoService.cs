namespace Domain.Logic.Services.Diaria.DevolucaoValor
{
    using Architecture;
    using Entities.Diaria.Solicitacao;
    using Interfaces.Repository.Modules.Diaria;
    using Interfaces.Service.Modules.Cadastro.Arquivo;
    using Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Interfaces.Service.Modules.Diaria;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System;

    public partial class DiariaDevolucaoSolicitacaoService : BaseService<DiariaSolicitacao>, IDiariaDevolucaoSolicitacaoService
    {
        private new readonly IDiariaSolicitacaoRepository _repository;
        private readonly IDiariaMotivoRepository _motivoRepository;
        private readonly IAnexoService _anexoService;
        private readonly IDocumentoService _documentoService;
        private readonly IDocumentoProcessoAdministrativoService _documentoProcessoAdministrativoService;

        public DiariaDevolucaoSolicitacaoService(IDiariaSolicitacaoRepository repository, IDiariaMotivoRepository motivoRepository, IAnexoService anexoService,
            IDocumentoProcessoAdministrativoService documentoProcessoAdministrativoService, IDocumentoService documentoService) : base(repository)
        {
            _repository = repository;
            _motivoRepository = motivoRepository;
            _anexoService = anexoService;
            _documentoProcessoAdministrativoService = documentoProcessoAdministrativoService;
            _documentoService = documentoService;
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