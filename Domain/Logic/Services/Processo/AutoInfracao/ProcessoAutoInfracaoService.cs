namespace Domain.Logic.Services.Processo.AutoInfracao
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using Entities.Autenticacao;
    using Entities.Fiscalizacao.DefesaRecurso;
    using Entities.Poco.Processo.Administrativo;
    using Entities.Processo.Administrativo;
    using Entities.Processo.AutoInfracao;
    using Interfaces.Infra.Architecture;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Repository.Modules.Financeiro.Boleto;
    using Interfaces.Repository.Modules.Processo;
    using Interfaces.Repository.Modules.Processo.Administrativo;
    using Interfaces.Repository.Modules.Processo.AutoInfracao;
    using Interfaces.Repository.Modules.SistemaLegado.Financeiro;
    using Interfaces.Service.Modules.Administracao;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Cadastro.Arquivo;
    using Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Interfaces.Service.Modules.Financeiro.Boleto;
    using Interfaces.Service.Modules.Financeiro.Processo.AutoInfracao;
    using Interfaces.Service.Modules.Fiscalizacao.Auto;
    using Interfaces.Service.Modules.Fiscalizacao.DefesaRecurso;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.Processo.AutoInfracao;
    using System;
    using System.Linq;
    using static System.DateTime;

    public partial class ProcessoAutoInfracaoService : BaseService<ProcessoAutoInfracao>, IProcessoAutoInfracaoService
    {
        private new readonly IProcessoAutoInfracaoRepository _repository;
        private readonly IProcessoAdministrativoRepository _processoAdmRepository;
        private readonly IProcessoMotivoRepository _processoMotivoRepository;
        private readonly IDocumentoService _documentoService;
        private readonly IDocumentoProcessoAdministrativoService _documentoProcessoAdmService;
        private readonly IProcessoAIInstanciaJulgadoraRepository _processoInstanciaRepository;
        private readonly IBoletoSistemaLegadoRepository _boletoSistemaLegadoRepository;
        private readonly IBoletoRetornoSistemaLegadoRepository _boletoRetornoSistemaLegadoRepository;
        private readonly IBoletoRepository _boletoRepository;
        private readonly IBoletoService _boletoService;
        private readonly IDefesaRecursoService _defesaRecursoService;
        private readonly IEnviarEmail _enviarEmail;
        private readonly IAutoInfracaoService _autoInfracaoService;
        private readonly INovoProcessoAdministrativoService _novoProcessoAdmService;
        private readonly IProcessoAIConfissaoDividaParcelaRepository _processoAIConfissaoDividaParcelaRepository;
        private readonly ITramitarProcessoAdministrativoService _tramitarProcessoAdmService;
        private readonly IAndamentoProcessoAdministrativoService _andamentoProcessoAdmService;
        private readonly IAnexoService _anexoService;
        private readonly IReceberProcessoAdministrativoService _receberProcessoAdmService;
        private readonly IAtribuirProcessoAdministrativoService _atiAtribuirProcessoAdmService;
        private readonly IProfissionalSistemaRepository _profissionalSistemaRepository;
        private readonly IArquivarDesarquivarProcessoAdministrativoService _arquivarDesarquivarProcessoAdmService;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IMensagemPadraoService _mensagemPadraoService;
        private readonly IGeraTituloProcessoAIService _geraTituloProcessoAIService;
        private readonly IProtocoloService _protocoloService;
        private readonly INotificacaoService _notificacaoService;
        private readonly IPessoaSimplificadaService _pessoaSimplificadaService;
        private readonly IPessoaRepository _pessoaRepository;
        private readonly ICalculoDataTermoInicialDividaAtivaAIService _calculoDataTermoInicialDividaAtivaAIService;

        public ProcessoAutoInfracaoService(IProcessoAutoInfracaoRepository repository,
            IProcessoMotivoRepository processoMotivoRepository,
            IDocumentoProcessoAdministrativoService documentoProcessoAdministrativoService,
            IProcessoAIInstanciaJulgadoraRepository processoInstanciaRepository,
            IProcessoAdministrativoRepository processoAdministrativoRepository,
            IBoletoSistemaLegadoRepository boletoGaleraRepository,
            IDocumentoService documentoService,
            IBoletoRetornoSistemaLegadoRepository boletoRetornoGaleraRepository,
            IBoletoService boletoService,
            IDefesaRecursoService defesaRecursoService,
            IEnviarEmail enviarEmail,
            IBoletoRepository boletoRepository,
            IAutoInfracaoService autoInfracaoService,
            INovoProcessoAdministrativoService novoProcessoAdministrativoService,
            IProcessoAIConfissaoDividaParcelaRepository processoAIConfissaoDividaParcelaRepository,
            ITramitarProcessoAdministrativoService tramitarProcessoAdministrativoService,
            IAndamentoProcessoAdministrativoService andamentoProcessoAdministrativoService,
            IReceberProcessoAdministrativoService receberProcessoAdministrativoService,
            IAtribuirProcessoAdministrativoService atiAtribuirProcessoAdministrativoService,
            IProfissionalSistemaRepository profissionalSistemaRepository,
            IAnexoService anexoService,
            IArquivarDesarquivarProcessoAdministrativoService arquivarDesarquivarProcessoAdministrativoService,
            IUsuarioRepository usuarioRepository,
            IMensagemPadraoService mensagemPadraoService,
            IGeraTituloProcessoAIService geraTituloProcessoAIService,
            IProtocoloService protocoloService,
            INotificacaoService notificacaoService,
            IPessoaSimplificadaService pessoaSimplificadaService,
            IPessoaRepository pessoaRepository,
            ICalculoDataTermoInicialDividaAtivaAIService calculoDataTermoInicialDividaAtivaAIService) : base(repository)
        {
            _repository = repository;
            _processoMotivoRepository = processoMotivoRepository;
            _documentoProcessoAdmService = documentoProcessoAdministrativoService;
            _processoInstanciaRepository = processoInstanciaRepository;
            _processoAdmRepository = processoAdministrativoRepository;
            _boletoSistemaLegadoRepository = boletoGaleraRepository;
            _documentoService = documentoService;
            _boletoRetornoSistemaLegadoRepository = boletoRetornoGaleraRepository;
            _boletoService = boletoService;
            _defesaRecursoService = defesaRecursoService;
            _enviarEmail = enviarEmail;
            _boletoRepository = boletoRepository;
            _autoInfracaoService = autoInfracaoService;
            _novoProcessoAdmService = novoProcessoAdministrativoService;
            _processoAIConfissaoDividaParcelaRepository = processoAIConfissaoDividaParcelaRepository;
            _tramitarProcessoAdmService = tramitarProcessoAdministrativoService;
            _andamentoProcessoAdmService = andamentoProcessoAdministrativoService;
            _receberProcessoAdmService = receberProcessoAdministrativoService;
            _atiAtribuirProcessoAdmService = atiAtribuirProcessoAdministrativoService;
            _profissionalSistemaRepository = profissionalSistemaRepository;
            _anexoService = anexoService;
            _arquivarDesarquivarProcessoAdmService = arquivarDesarquivarProcessoAdministrativoService;
            _usuarioRepository = usuarioRepository;
            _mensagemPadraoService = mensagemPadraoService;
            _geraTituloProcessoAIService = geraTituloProcessoAIService;
            _protocoloService = protocoloService;
            _notificacaoService = notificacaoService;
            _pessoaSimplificadaService = pessoaSimplificadaService;
            _pessoaRepository = pessoaRepository;
            _calculoDataTermoInicialDividaAtivaAIService = calculoDataTermoInicialDividaAtivaAIService;
        }

        public ProcessoAutoInfracao ObterPorID(int processoAutoInfracaoID)
        {
            var processoAutoInfracao = _repository.ObterPorID(processoAutoInfracaoID);
            if (processoAutoInfracao != null) return processoAutoInfracao;

            processoAutoInfracao = new ProcessoAutoInfracao();
            processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível obter o Processo de Auto de Infração!");
            return processoAutoInfracao;
        }

        public ProcessoAutoInfracao ObterParaVisualizar(int processoAutoInfracaoID)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            if (processoAutoInfracao.ProcessoAdministrativo.InteressadosAtivos.Count() > 1)
            {
                processoAutoInfracao.AdicionarQuebraDeRegra("O Processo Administrativo possui mais de um interessado ativo, modifique o mesmo para conter apenas um interessado!");
                return processoAutoInfracao;
            }

            processoAutoInfracao.Recursos.ToList().ForEach(recurso => recurso.DefesaRecurso.Anexos = _anexoService.ObterAtivosSemArquivoPorChaveENomeTabela(recurso.DefesaRecursoID, typeof(DefesaRecurso).FullName));
            return processoAutoInfracao;
        }

        public ProcessoAutoInfracao ObterParaVisualizarPorAutuado(int processoAutoInfracaoID, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterParaVisualizar(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            var cpfCnpjAutuado = usuarioLogado.EhEmpresaSistema ? usuarioLogado.CNPJ ?? usuarioLogado.CPF : usuarioLogado.CPF;
            var nomeAutuado = usuarioLogado.EhEmpresaSistema ? usuarioLogado.NomeFantasia ?? usuarioLogado.Nome : usuarioLogado.Nome;

            if (processoAutoInfracao.ObterAutuado().CpfCnpj != cpfCnpjAutuado)
                processoAutoInfracao.AdicionarQuebraDeRegra($"O processo não pertence ao usuário {nomeAutuado}!");

            return processoAutoInfracao;
        }

        public ProcessoAutoInfracao GerarTituloFinanceiro(int processoAutoInfracaoID, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterParaGerarTituloFinanceiro(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            var titulo = _geraTituloProcessoAIService.Gerar(processoAutoInfracao, usuarioLogado);
            if (!titulo.EhValido)
            {
                processoAutoInfracao.AdicionarQuebrasDeRegra(titulo.ObterMensagens());
                return processoAutoInfracao;
            }

            processoAutoInfracao.ProcessoAIJulgamentoValido.AtribuirTituloFinanceiro(titulo, usuarioLogado.UsuarioID);
            processoAutoInfracao.AdicionarHistoricoAtualizarUltimaAcaoNoProcesso(EAcaoProcessoAutoInfracao.Título_Financeiro_Gerado, usuarioLogado.UsuarioID);
            if (!processoAutoInfracao.ProcessoAIJulgamentoValido.EhValido)
            {
                processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAIJulgamentoValido.ObterMensagens());
                return processoAutoInfracao;
            }

            if (_repository.Atualizar(processoAutoInfracao))
            {
                processoAutoInfracao.AdicionarMensagemDeSucesso("Título financeiro gerado com sucesso!");
                processoAutoInfracao.AdicionarMensagemDeSucesso("Atenção!O título financeiro foi gerado sem boleto, para que o boleto sejá gerado é necessário utilizar a funcionalidade de impressão!");
            }
            else
                processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível gerar o título financeiro!");

            return processoAutoInfracao;
        }

        public ProcessoAutoInfracao AlterarTipoProcesso(int processoAutoInfracaoID, ETipoProcessoAutoInfracao tipoProcessoAI, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.AlterarTipoDoProcesso(usuarioLogado.UsuarioID, tipoProcessoAI);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            if (_repository.Atualizar(processoAutoInfracao))
                processoAutoInfracao.AdicionarMensagemDeSucesso("Tipo do Processo alterado com sucesso!");
            else
                processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível alterar o tipo do processo!");

            return processoAutoInfracao;
        }

        public ProcessoAutoInfracao GerarSegundaViaBoleto(int processoAutoInfracaoID, DateTime dataValidade, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterParaGerar2ViaBoleto(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            var boletoSegundaVia = _boletoService.GerarSegundaVia(dataValidade, processoAutoInfracao.ProcessoAIJulgamentoValido.Titulo.GuiasAtivas.Select(g => g.BoletoID ?? 0).First(), usuarioLogado);
            if (!boletoSegundaVia.EhValido)
            {
                processoAutoInfracao.AdicionarQuebrasDeRegra(boletoSegundaVia.ObterMensagens());
                return processoAutoInfracao;
            }

            processoAutoInfracao.AdicionarMensagemDeSucesso("2ª via do boleto gerada com sucesso!");
            return processoAutoInfracao;
        }

        public ProcessoAutoInfracao BloquearDesbloquearEmissaoDeCertidao(int processoAutoInfracaoID, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterParaBloquearOuDesbloquearCertidao(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.BloquearDesbloquearEmissaoDeCertidao(usuarioLogado.UsuarioID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            if (_repository.Atualizar(processoAutoInfracao))
                processoAutoInfracao.AdicionarMensagemDeSucesso($"{(processoAutoInfracao.BloquearEmissaoDeCertidao ? "Bloqueio" : "Desbloqueio")} de emissão de certidão realizado com sucesso!");
            else
                processoAutoInfracao.AdicionarQuebraDeRegra($"Não foi possível realizar o {(processoAutoInfracao.BloquearEmissaoDeCertidao ? "bloqueio" : "desbloqueio")} de emissão de certidão!");

            return processoAutoInfracao;
        }

        public ProcessoAutoInfracao DevolverParaInstrucao(ProcessoAutoInfracao processoAutoInfracaoTela, UsuarioLogado usuarioLogado)
        {
            processoAutoInfracaoTela.SituacaoValorID = ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA;
            var processoAutoInfracao = AtualizarSituacao(processoAutoInfracaoTela, usuarioLogado);

            if (processoAutoInfracao.EhValido)
                processoAutoInfracao.AdicionarMensagemDeSucesso("Devolução realizada com sucesso!");
            else
                processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível realizar a devolução!");

            return processoAutoInfracao;
        }

        public ProcessoAutoInfracao AlterarModalidade(ProcessoAutoInfracao processoAutoInfracaoTela, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoTela.ProcessoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracaoTela.ProcessoMotivoModalidade = processoAutoInfracaoTela.ProcessoMotivoModalidadeID.HasValue ? _processoMotivoRepository.ObterPorID(processoAutoInfracaoTela.ProcessoMotivoModalidadeID.Value) : null;
            processoAutoInfracao.AlterarModalidade(processoAutoInfracaoTela, usuarioLogado.UsuarioID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            if (_repository.Atualizar(processoAutoInfracao))
                processoAutoInfracao.AdicionarMensagemDeSucesso("Modalidade alterada com sucesso!");
            else
                processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível alterar a modalidade!");

            return processoAutoInfracao;
        }

        private ProcessoAutoInfracao ProcedimentoAtualizar(ProcessoAutoInfracao processoAutoInfracao, ESituacaoProcessoAutoInfracao situacaoValorID, UsuarioLogado usuarioLogado)
        {
            switch ((EAtualizarSituacaoProcessoAutoInfracao)situacaoValorID)
            {
                case EAtualizarSituacaoProcessoAutoInfracao.ARQUIVADO:
                case EAtualizarSituacaoProcessoAutoInfracao.NULIDADE:
                    var processoArquivar = new ProcessoAdministrativo
                    {
                        ProcessoAdministrativoID = processoAutoInfracao.ProcessoAdministrativoID,
                        ProcessoMotivoID = processoAutoInfracao.ProcessoMotivoID,
                        Descricao = processoAutoInfracao.Justificativa
                    };
                    processoAutoInfracao.ProcessoAdministrativo = _arquivarDesarquivarProcessoAdmService.Arquivar(processoArquivar, usuarioLogado);
                    if (processoAutoInfracao.ProcessoAdministrativo.EhValido) return processoAutoInfracao;

                    processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
                    return processoAutoInfracao;
                case EAtualizarSituacaoProcessoAutoInfracao.PRESCRITO:
                    processoAutoInfracao.Justificativa = situacaoValorID.Descricao();
                    return ProcedimentoAtualizarAndamentoProcessoAdministrativo(processoAutoInfracao, usuarioLogado);
                case EAtualizarSituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA:
                    processoAutoInfracao.Justificativa = situacaoValorID.Descricao();
                    return ProcedimentoAtualizarParaDividaAtiva(processoAutoInfracao, usuarioLogado);
                case EAtualizarSituacaoProcessoAutoInfracao.REANÁLISE:
                    return ProcedimentoAtualizarParaReanalise(processoAutoInfracao, usuarioLogado);
                case EAtualizarSituacaoProcessoAutoInfracao.APRESENTAR_RECURSO:
                    return ProcedimentoAtualizarParaApresentarRecurso(processoAutoInfracao, usuarioLogado.UsuarioID);
                case EAtualizarSituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA:
                    return ProcedimentoAtualizarParaDevolvidoPelaDividaAtiva(processoAutoInfracao, usuarioLogado);
            }

            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao ProcedimentoAtualizarAndamentoProcessoAdministrativo(ProcessoAutoInfracao processoAutoInfracao, UsuarioLogado usuarioLogado)
        {
            processoAutoInfracao.ProcessoAdministrativo = _andamentoProcessoAdmService.Atualizar(processoAutoInfracao.ProcessoAdministrativoID, processoAutoInfracao.Justificativa, usuarioLogado);
            if (processoAutoInfracao.ProcessoAdministrativo.EhValido) return processoAutoInfracao;

            processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao ProcedimentoAtualizarParaReanalise(ProcessoAutoInfracao processoAutoInfracao, UsuarioLogado usuarioLogado)
        {
            ProcedimentoAtualizarAndamentoProcessoAdministrativo(processoAutoInfracao, usuarioLogado);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            var julgamentoCancelar = processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last();
            julgamentoCancelar.Cancelar(usuarioLogado.UsuarioID);
            if (julgamentoCancelar.EhValido) return processoAutoInfracao;

            processoAutoInfracao.AdicionarQuebrasDeRegra(julgamentoCancelar.ObterMensagens());
            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao ProcedimentoAtualizarParaApresentarRecurso(ProcessoAutoInfracao processoAutoInfracao, int usuarioID)
        {
            if (!processoAutoInfracao.ObterRecursoAtivosPorInstanciaJulgadora(processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().ProcessoAIInstanciaJulgadora?.ProcessoAIProximaInstanciaJulgadora?.TipoInstanciaJulgadoraValorID ?? 0).Any()) return processoAutoInfracao;

            processoAutoInfracao.Recursos.Last(r => r.SituacaoValorID == ESituacaoProcessoAIRecurso.ATIVO && r.ProcessoAIInstanciaJulgadoraID == processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadoraID).Cancelar(usuarioID);
            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao ProcedimentoAtualizarParaDividaAtiva(ProcessoAutoInfracao processoAutoInfracao, UsuarioLogado usuarioLogado)
        {
            ProcedimentoAtualizarAndamentoProcessoAdministrativo(processoAutoInfracao, usuarioLogado);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            var processoTramite = new ProcessoAdmTramitar { AreaDestinoID = (int)EArea.ÁREA_DE_DÍVIDA_ATIVA, ProcessoAdministrativoID = processoAutoInfracao.ProcessoAdministrativoID, UsuarioID = usuarioLogado.UsuarioID };
            processoAutoInfracao.ProcessoAdministrativo = _tramitarProcessoAdmService.Tramitar(processoTramite, usuarioLogado);
            if (processoAutoInfracao.ProcessoAdministrativo.EhValido) return processoAutoInfracao;

            processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao ProcedimentoAtualizarParaDevolvidoPelaDividaAtiva(ProcessoAutoInfracao processoAutoInfracao, UsuarioLogado usuarioLogado)
        {
            processoAutoInfracao = ReceberProcessoAdministrativo(processoAutoInfracao, usuarioLogado);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            ProcedimentoAtualizarAndamentoProcessoAdministrativo(processoAutoInfracao, usuarioLogado);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            var processoTramite = new ProcessoAdmTramitar { AreaDestinoID = (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA, ProcessoAdministrativoID = processoAutoInfracao.ProcessoAdministrativoID, UsuarioID = usuarioLogado.UsuarioID };
            processoAutoInfracao.ProcessoAdministrativo = _tramitarProcessoAdmService.Tramitar(processoTramite, usuarioLogado);
            if (processoAutoInfracao.ProcessoAdministrativo.EhValido) return processoAutoInfracao;

            processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao ReceberProcessoAdministrativo(ProcessoAutoInfracao processoAutoInfracao, UsuarioLogado usuarioLogado)
        {
            if (processoAutoInfracao.ProcessoAdministrativo.UsuarioRecebimentoAtualID.HasValue) return processoAutoInfracao;

            processoAutoInfracao.ProcessoAdministrativo = _receberProcessoAdmService.Receber(processoAutoInfracao.ProcessoAdministrativoID, usuarioLogado);
            if (processoAutoInfracao.ProcessoAdministrativo.EhValido) return processoAutoInfracao;

            processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao ObterParaGerarTituloFinanceiro(int processoAutoInfracaoID)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.VerificaSePodeGerarTituloFinanceiro();
            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao ObterParaGerar2ViaBoleto(int processoAutoInfracaoID)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.VerificaSePodeGerar2ViaBoleto();
            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao ObterParaBloquearOuDesbloquearCertidao(int processoAutoInfracaoID)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.VerificaSePodeBloquearOuDesbloquearEmissaoDeCertidao();
            return processoAutoInfracao;
        }
        private void EnviarEmailComNotificacao(string assunto, string numeroProcesso, string mensagem, int usuarioNotificadoID, UsuarioLogado usuarioLogado)
        {
            var argumentosEmail = new object[] { numeroProcesso, mensagem, usuarioLogado.Nome, Now.ToString("F") };
            var tipoMensagemPadrao = ETipoMensagemPadrao.Email_Processos_de_Auto_de_Infração;
            var usuario = _usuarioRepository.ObterPorID(usuarioNotificadoID);
            _enviarEmail.EnviarEmailNotificador(usuario.Email, tipoMensagemPadrao, argumentosEmail, assunto);
            GerarNotificacao(assunto, usuario, tipoMensagemPadrao, argumentosEmail, usuarioLogado);
        }
        private void GerarNotificacao(string assunto, Usuario usuarioNotificado, ETipoMensagemPadrao tipoMensagemPadrao, object[] argumentosEmail, UsuarioLogado usuarioLogado)
        {
            var mensagemPadrao = _mensagemPadraoService.ObterMensagemPadraoAtiva(tipoMensagemPadrao, argumentosEmail);
            if (mensagemPadrao == null || !mensagemPadrao.EhValido) return;

            var notificacao = new Entities.Administracao.Notificacao.Notificacao { Mensagem = mensagemPadrao.MensagemFormatada, Titulo = assunto };

            notificacao.Usuarios.Add(usuarioNotificado);
            _notificacaoService.Inserir(notificacao, usuarioLogado);
        }
    }
}