namespace Domain.Logic.Services.Diaria.Solicitacao
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.Diaria.Solicitacao;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.Cadastro.Municipio;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using Interfaces.Repository.Modules.Diaria;
    using Interfaces.Repository.Modules.Reuniao.Agenda;
    using Interfaces.Service.Modules.Administracao;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Cadastro.Arquivo;
    using Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Interfaces.Service.Modules.Diaria;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System;

    public partial class DiariaSolicitacaoService : BaseService<DiariaSolicitacao>, IDiariaSolicitacaoService
    {
        private new readonly IDiariaSolicitacaoRepository _repository;
        private readonly IPessoaFisicaRepository _pessoaFisicaRepository;
        private readonly IProtocoloService _protocoloService;
        private readonly IDiariaDeslocamentoTerrestreRepository _deslocamentoTerrestreRepository;
        private readonly IAnexoService _anexoService;
        private readonly IFeriadoRepository _feriadoRepository;
        private readonly IConfiguracaoModuloRepository _configuracaoModuloRepository;
        private readonly IDiariaEspeciePagamentoRepository _especiePagamentoRepository;
        private readonly IDiariaAlcadaAprovacaoRepository _alcadaAprovacaoRepository;
        private readonly INotificacaoService _notificacaoService;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IMensagemPadraoService _mensagemPadraoService;
        private readonly IDiariaMotivoRepository _motivoRepository;
        private readonly IDiariaAutorizadorService _diariaAutorizadorService;
        private readonly IAgendaReuniaoRepository _agendaReuniaoRepository;
        private readonly IMunicipioRepository _municipioRepository;
        private readonly IDocumentoProcessoAdministrativoService _documentoProcessoAdministrativoService;
        private readonly IDocumentoService _documentoService;

        public DiariaSolicitacaoService(IDiariaSolicitacaoRepository repository, IPessoaFisicaRepository pessoaFisicaRepository, IProtocoloService protocoloService,
            IDiariaDeslocamentoTerrestreRepository deslocamentoTerrestreRepository, IAnexoService anexoService, IFeriadoRepository feriadoRepository,
            IConfiguracaoModuloRepository configuracaoModuloRepository, IDiariaEspeciePagamentoRepository especiePagamentoRepository, IDiariaAlcadaAprovacaoRepository alcadaAprovacaoRepository,
            INotificacaoService notificacaoService, IUsuarioRepository usuarioRepository, IMensagemPadraoService mensagemPadraoService, IDiariaMotivoRepository motivoRepository,
            IDiariaAutorizadorService diariaAutorizadorService, IAgendaReuniaoRepository agendaReuniaoRepository, IMunicipioRepository municipioRepository,
            IDocumentoProcessoAdministrativoService documentoProcessoAdministrativoService, IDocumentoService documentoService) : base(repository)
        {
            _repository = repository;
            _pessoaFisicaRepository = pessoaFisicaRepository;
            _protocoloService = protocoloService;
            _deslocamentoTerrestreRepository = deslocamentoTerrestreRepository;
            _anexoService = anexoService;
            _feriadoRepository = feriadoRepository;
            _configuracaoModuloRepository = configuracaoModuloRepository;
            _especiePagamentoRepository = especiePagamentoRepository;
            _alcadaAprovacaoRepository = alcadaAprovacaoRepository;
            _notificacaoService = notificacaoService;
            _usuarioRepository = usuarioRepository;
            _mensagemPadraoService = mensagemPadraoService;
            _motivoRepository = motivoRepository;
            _diariaAutorizadorService = diariaAutorizadorService;
            _agendaReuniaoRepository = agendaReuniaoRepository;
            _municipioRepository = municipioRepository;
            _documentoProcessoAdministrativoService = documentoProcessoAdministrativoService;
            _documentoService = documentoService;
        }

        public DiariaSolicitacao ObterParaAlterar(int diariaSolicitacaoID)
        {
            var solicitacao = ObterPorID(diariaSolicitacaoID);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.PENDENTE);
            if (!solicitacao.EhValido) return solicitacao;

            foreach (var sumarioAnexo in solicitacao.Anexos)
            {
                sumarioAnexo.Anexo = _anexoService.ObterPorArquivoID(sumarioAnexo.SumarioAnexo.ArquivoID);
            }

            return solicitacao;
        }

        public DiariaSolicitacao AlterarSituacao(DiariaSolicitacao solicitacaoTela, UsuarioLogado usuarioLogado)
        {
            var solicitacao = _repository.ObterPorGuid(solicitacaoTela.Id);
            if (solicitacao == null)
            {
                solicitacao = new DiariaSolicitacao();
                solicitacao.AdicionarQuebraDeRegra("Não foi possível obter a solicitação!");
                return solicitacao;
            }

            solicitacaoTela.Motivo = solicitacaoTela.DiariaMotivoID.HasValue ? _motivoRepository.ObterPorID(solicitacaoTela.DiariaMotivoID) : null;
            solicitacao.AlterarSituacao(solicitacaoTela, usuarioLogado.UsuarioID);
            if (!solicitacao.EhValido) return solicitacao;

            if (_repository.Atualizar(solicitacao))
                solicitacao.AdicionarMensagemDeSucesso($"A situação da solicitação de diária nº {solicitacao.Protocolo?.ProtocoloFormatado} foi alterada com sucesso!");
            else
                solicitacao.AdicionarQuebraDeRegra($"Não foi possível alterar a situação da solicitação de diária nº {solicitacao.Protocolo?.ProtocoloFormatado}!");

            return solicitacao;
        }

        public DiariaSolicitacao Cancelar(Guid codigo, string justificativa, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorGuid(codigo);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.Cancelar(justificativa, usuarioLogado.UsuarioID);
            if (!solicitacao.EhValido) return solicitacao;

            if (_repository.Atualizar(solicitacao))
                solicitacao.AdicionarMensagemDeSucesso($"Cancelamento da solicitação de diária {solicitacao.Protocolo?.ProtocoloFormatado} realizado com sucesso!");
            else
                solicitacao.AdicionarQuebraDeRegra($"Não foi possível realizar o cancelamento da solicitação de diária {solicitacao.Protocolo?.ProtocoloFormatado}!");

            return solicitacao;
        }

        private DiariaSolicitacao ObterPorID(int diariaSolicitacaoID)
        {
            var solicitacao = _repository.ObterPorID(diariaSolicitacaoID);
            if (solicitacao != null) return solicitacao;

            solicitacao = new DiariaSolicitacao();
            solicitacao.AdicionarQuebraDeRegra("Solicitação não encontrada!");
            return solicitacao;
        }
        private DiariaSolicitacao ObterPorGuid(Guid id)
        {
            var solicitacao = _repository.ObterPorGuid(id);
            if (solicitacao != null) return solicitacao;

            solicitacao = new DiariaSolicitacao();
            solicitacao.AdicionarQuebraDeRegra("Solicitação não encontrada!");
            return solicitacao;
        }
        private void AtualizarPasso(DiariaSolicitacao diariaSolicitacao)
        {
            if (_repository.Atualizar(diariaSolicitacao))
                diariaSolicitacao.AdicionarMensagemDeSucesso($"{diariaSolicitacao.UltimaAcaoValorID.Descricao()} foi informado com sucesso!");
            else
                diariaSolicitacao.AdicionarQuebraDeRegra($"Não foi possível atualizar o {diariaSolicitacao.UltimaAcaoValorID.Descricao()}!");
        }
    }
}