namespace Domain.Logic.Services.Diaria.Solicitacao
{
    using Architecture;
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Diaria.Solicitacao;
    using Entities.Poco.Diaria.Solicitacao;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Diaria;
    using Interfaces.Service.Modules.Cadastro.Arquivo;
    using Interfaces.Service.Modules.Diaria;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System;
    using System.Linq;

    public partial class AtualizarSituacaoDiariaSolicitacaoService : BaseService<DiariaSolicitacao>, IAtualizarSituacaoDiariaSolicitacaoService
    {
        private new readonly IDiariaSolicitacaoRepository _repository;
        private readonly INovoProcessoAdministrativoService _processoAdmService;
        private readonly IDocumentoProcessoAdministrativoService _documentoProcessoAdmService;
        private readonly IReceberProcessoAdministrativoService _receberProcessoAdmService;
        private readonly IDocumentoService _documentoService;
        private readonly IConfiguracaoModuloRepository _configuracaoModuloRepository;
        private readonly ITramitarProcessoAdministrativoService _tramitarProcessoAdmService;

        public AtualizarSituacaoDiariaSolicitacaoService(IDiariaSolicitacaoRepository repository,
            INovoProcessoAdministrativoService processoAdmService,
            IDocumentoProcessoAdministrativoService documentoProcessoAdmService, IReceberProcessoAdministrativoService receberProcessoAdmService, IDocumentoService documentoService,
            IConfiguracaoModuloRepository configuracaoModuloRepository, ITramitarProcessoAdministrativoService tramitarProcessoAdmService) : base(repository)
        {
            _repository = repository;
            _processoAdmService = processoAdmService;
            _documentoProcessoAdmService = documentoProcessoAdmService;
            _receberProcessoAdmService = receberProcessoAdmService;
            _documentoService = documentoService;
            _configuracaoModuloRepository = configuracaoModuloRepository;
            _tramitarProcessoAdmService = tramitarProcessoAdmService;
        }

        public AtualizarDiariaSolicitacaoPoco Atualizar(Action<int, int> atualizacaoProcesso, Action<string> fimAtualizacaoProcesso, UsuarioLogado usuarioLogado)
        {
            var solicitacoesGerarProcesso = _repository.ObterComSituacaoGerarProcesso().ToList();
            var solicitacoesAssinadas = _repository.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados().ToList();
            var solicitacoesParaBloquearPorFaltaDePrestacaoDeContas = _repository.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas().ToList();
            var solicitacoesParaAnexarDocReembolsoNoProcessoAdm = _repository.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm().ToList();
            var solicitacoes = solicitacoesGerarProcesso.Union(solicitacoesAssinadas).Union(solicitacoesParaBloquearPorFaltaDePrestacaoDeContas).Union(solicitacoesParaAnexarDocReembolsoNoProcessoAdm).ToList();
            var atualizacao = new AtualizarDiariaSolicitacaoPoco { Total = solicitacoes.GroupBy(s => s.DiariaSolicitacaoID).Count() };

            if (atualizacao.Total > 0)
            {
                foreach (var diarias in solicitacoes.GroupBy(s => s.DiariaSolicitacaoID))
                {
                    var diaria = diarias.First();
                    if (diaria.DeveGerarProcessoAdministrativo())
                        GerarProcessos(atualizacao, diaria, usuarioLogado);

                    if (diaria.DeveAtualizarSituacaoAposAssinatura())
                        AtualizarSolicitacoesAssinadas(atualizacao, diaria, usuarioLogado.UsuarioID);

                    if (diaria.DeveAdicionarBloqueio())
                        BloquearSolicitacaoPorFaltaDePrestacaoDeContas(atualizacao, diaria, usuarioLogado.UsuarioID);

                    if (diaria.DeveAnexarDocumentosDoReembolsoDoProcessoAdm())
                        AnexarDocumentosDoReembolsoNoProcessoAdministrativo(atualizacao, diaria, usuarioLogado);

                    atualizacao.QtdProcessados++;
                    atualizacaoProcesso(atualizacao.Total, atualizacao.QtdProcessados);
                }
            }
            else
                atualizacao.Mensagens.Add("Não foram encontradas solicitações para realizar atualização!");

            fimAtualizacaoProcesso(string.Join("<br>", atualizacao.Mensagens));
            return atualizacao;
        }

        private void AtualizarSolicitacoesAssinadas(AtualizarDiariaSolicitacaoPoco atualizacao, DiariaSolicitacao diaria, int usuarioID)
        {
            diaria.AtualizarSituacaoAposAssinatura(usuarioID);
            if (diaria.EhValido)
            {
                if (_repository.Atualizar(diaria))
                    diaria.AdicionarMensagemDeSucesso($"Solicitação nº {diaria.Protocolo.ProtocoloFormatado} foi atualizada para {diaria.SituacaoValorID.Descricao()}!");
                else
                    diaria.AdicionarQuebraDeRegra($"Não foi possível atualizar a Solicitação nº {diaria.Protocolo.ProtocoloFormatado}!");
            }

            atualizacao.AdicionarMensagem(diaria.ObterMensagensPorExtenso(), diaria.EhValido);
        }
    }
}