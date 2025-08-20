namespace Domain.Logic.Services.Diaria.Cotacao
{
    using Entities.Diaria.Solicitacao;
    using Interfaces.Infra.Architecture;
    using Interfaces.Repository.Modules.Diaria;
    using Interfaces.Service.Modules.Administracao;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Interfaces.Service.Modules.Diaria;
    using System;

    public partial class DiariaCotacaoPassagemService : BaseSolicitacaoDiariaService, IDiariaCotacaoPassagemService
    {
        private readonly IAnexoService _anexoService;
        private readonly IDiariaMotivoRepository _motivoRepository;
        private readonly IDiariaAutorizadorRepository _autorizadorRepository;
        private readonly IDiariaEspeciePagamentoRepository _especiePagamentoRepository;

        public DiariaCotacaoPassagemService(IDiariaSolicitacaoRepository repository, INotificacaoService notificacaoService,
            IMensagemPadraoService mensagemPadraoService, IEnviarEmail enviarEmail, IAnexoService anexoService, IDiariaMotivoRepository motivoRepository,
            IDiariaAutorizadorRepository autorizadorRepository, IDiariaEspeciePagamentoRepository especiePagamentoRepository)
            : base(repository, notificacaoService, mensagemPadraoService, enviarEmail)
        {
            _anexoService = anexoService;
            _motivoRepository = motivoRepository;
            _autorizadorRepository = autorizadorRepository;
            _especiePagamentoRepository = especiePagamentoRepository;
        }

        public DiariaSolicitacao ObterParaVisualizarCotacao(Guid codigo)
        {
            var solicitacao = ObterPorGuid(codigo);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.VerificaSePossuiCotacaoValida();
            return solicitacao;
        }
    }
}