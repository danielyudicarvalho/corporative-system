namespace Application.Logic.Processo.AutoInfracao
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Fiscalizacao.DefesaRecurso;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using Domain.Logic.Interfaces.Repository.Modules.Processo;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using Domain.Logic.Interfaces.Service.Modules.Processo.AutoInfracao;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.AutoInfracao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Processo;
    using ViewModel.Processo.AutoInfracao;
    using ViewModel.Processo.AutoInfracao.ApresentarRecurso;
    using ViewModel.Processo.AutoInfracao.Distribuir;
    using ViewModel.Processo.AutoInfracao.Distribuir.Parecer;
    using ViewModel.Processo.AutoInfracao.Julgamento;
    using ViewModel.Processo.AutoInfracao.Julgamento.Decicao;
    using ViewModel.Processo.AutoInfracao.Novo;
    using ViewModel.Processo.AutoInfracao.Relatorio;
    using ViewModel.Processo.AutoInfracao.Visualizar;

    public partial class ProcessoAutoInfracaoApplication : BaseApplication<ProcessoAutoInfracao>, IProcessoAutoInfracaoApplication
    {
        private readonly IProcessoAutoInfracaoRepository _repository;
        private readonly IProcessoAutoInfracaoService _service;
        private readonly IAtualizarProcessoAIService _atualizarProcessoAiService;
        private readonly IProcessoMotivoRepository _processoMotivoRepository;
        private readonly IProcessoAIInstanciaJulgadoraRepository _processoAIInstanciaJulgadoraRepository;

        public ProcessoAutoInfracaoApplication(IProcessoAutoInfracaoRepository repository, IProcessoAutoInfracaoService service, IAtualizarProcessoAIService atualizarProcessoAiService, IProcessoMotivoRepository processoMotivoRepository,
            IProcessoAIInstanciaJulgadoraRepository processoAIInstanciaJulgadoraRepository)
        {
            _repository = repository;
            _service = service;
            _atualizarProcessoAiService = atualizarProcessoAiService;
            _processoMotivoRepository = processoMotivoRepository;
            _processoAIInstanciaJulgadoraRepository = processoAIInstanciaJulgadoraRepository;
        }

        public VisualizarProcessoAutoInfracaoViewModel ObterParaVisualizar(int processoAutoInfracaoID)
        {
            Entidade = _service.ObterParaVisualizar(processoAutoInfracaoID);

            var viewModel = Entidade.EhValido ? Mapper.Map<VisualizarProcessoAutoInfracaoViewModel>(Entidade) : new VisualizarProcessoAutoInfracaoViewModel();
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarProcessoAutoInfracaoViewModel ObterParaVisualizarPorAutuado(int processoAutoInfracaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterParaVisualizarPorAutuado(processoAutoInfracaoID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarProcessoAutoInfracaoViewModel>(Entidade);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public AtualizarSituacaoProcessoAIViewModel AtualizarSituacao(AtualizarSituacaoProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AtualizarSituacao(Mapper.Map<ProcessoAutoInfracao>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public AlterarTipoProcessoAIViewModel AlterarTipoProcesso(AlterarTipoProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AlterarTipoProcesso(viewModel.ProcessoAutoInfracaoID, viewModel.TipoProcessoValorID ?? 0, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public void Novo(NovoProcessoAutoInfracaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Novo(Mapper.Map<ProcessoAutoInfracao>(viewModel), usuarioLogado);
        }

        public ApresentarRecursoProcessoAIViewModel ObterParaApresentarRecurso(string numeroProtocolo, string cpfCnpj, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterParaApresentarRecurso(numeroProtocolo, cpfCnpj, usuarioLogado);

            var viewModel = Entidade.EhValido ? Mapper.Map<ApresentarRecursoProcessoAIViewModel>(Entidade) : new ApresentarRecursoProcessoAIViewModel();
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ApresentarRecursoProcessoAIViewModel ApresentarRecurso(ApresentarRecursoProcessoAIViewModel viewModel, string nomeDoBancoArquivoAtivo, string enderecoDaAplicacao, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ApresentarRecurso(viewModel.ProcessoAutoInfracaoID, Mapper.Map<DefesaRecurso>(viewModel), nomeDoBancoArquivoAtivo, enderecoDaAplicacao, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public GerarProcessoAutoInfracaoViewModel GerarProcessoAutoInfracao(GerarProcessoAutoInfracaoViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarProcessoAutoInfracao(Mapper.Map<ProcessoAutoInfracao>(viewModel), viewModel.RelatorioFichaVisita, viewModel.RelatoriosInstrucoes, viewModel.RelatoriosRecursos, viewModel.RelatorioBoletoQuite, nomeDoBancoArquivoAtivo, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public void DistribuirProcesso(DistribuirProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Distribuir(viewModel.ProcessoAutoInfracaoID, Mapper.Map<ProcessoAIJulgamentoRelator>(viewModel), usuarioLogado);
        }

        public DistribuirInstrucaoTecnicaProcessoAIViewModel DistribuirInstrucaoTecnica(DistribuirInstrucaoTecnicaProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.DistribuirInstrucaoTecnica(viewModel.ProcessoAutoInfracaoID, viewModel.ProcessoAIJulgamentoID, viewModel.AnalistaTecnicoPessoaID ?? 0, usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public void InformarDecisaoInstancia(DecisaoInstanciaProcessoAIViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarDecisaoInstancia(viewModel.ProcessoAutoInfracaoID, Mapper.Map<ProcessoAIJulgamento>(viewModel), viewModel.UsuarioID ?? 0, nomeBanco, usuarioLogado);
        }

        public AtualizarProcessoAIViewModel AtualizarProcessos(Action<int, int> atualizacaoProcesso, Action<string> fimAtualizacaoProcesso, UsuarioLogado usuarioLogado)
        {
            return Mapper.Map<AtualizarProcessoAIViewModel>(_atualizarProcessoAiService.AtualizarProcessos(atualizacaoProcesso, fimAtualizacaoProcesso, usuarioLogado));
        }

        public VisualizarProcessoAutoInfracaoViewModel GerarTituloFinanceiro(int processoAutoInfracaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarTituloFinanceiro(processoAutoInfracaoID, usuarioLogado);

            var viewModel = Entidade.EhValido ? Mapper.Map<VisualizarProcessoAutoInfracaoViewModel>(Entidade) : new VisualizarProcessoAutoInfracaoViewModel();
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public Gerar2ViaBoletoProcessoAIViewModel GerarSegundaViaBoleto(Gerar2ViaBoletoProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarSegundaViaBoleto(viewModel.ProcessoAutoInfracaoID, viewModel.DataVencimentoBoleto ?? DateTime.MinValue, usuarioLogado);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarProcessoAutoInfracaoViewModel BloquearDesbloquearCertidao(int processoAutoInfracaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.BloquearDesbloquearEmissaoDeCertidao(processoAutoInfracaoID, usuarioLogado);

            var viewModel = Entidade.EhValido ? Mapper.Map<VisualizarProcessoAutoInfracaoViewModel>(Entidade) : new VisualizarProcessoAutoInfracaoViewModel();
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarProcessoAutoInfracaoViewModel Interromper(int processoAutoInfracaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Interromper(processoAutoInfracaoID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarProcessoAutoInfracaoViewModel>(Entidade);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarProcessoAutoInfracaoViewModel RemoverImpedimento(int processoAutoInfracaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.RemoverImpedimento(processoAutoInfracaoID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarProcessoAutoInfracaoViewModel>(Entidade);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public AtualizarSituacaoProcessoAIViewModel DevolverParaInstrucao(AtualizarSituacaoProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.DevolverParaInstrucao(Mapper.Map<ProcessoAutoInfracao>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ProcessoMotivoViewModel ObterProcessoMotivoNulidadeUltimoJulgamento(int processoAutoInfracaoID)
        {
            return Mapper.Map<ProcessoMotivoViewModel>(_service.ObterProcessoMotivoNulidadeUltimoJulgamento(processoAutoInfracaoID));
        }

        public EmissorDeRelatorio EmitirRelatorioPrazoRelatoRelator(ProcessoAIRelatadoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel.RelatorPessoaID = usuarioLogado.PessoaID;

            return usuarioLogado.EhFuncionarioDoCrea ? ConfigurarFiltrosRelatorio(viewModel, new EmissorDeRelatorio("Processo/AutoInfracao/RelatorProcessoAI")) : null;
        }

        public EmissorDeRelatorio EmitirRelatorioPrazoRelato(ProcessoAIRelatadoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            return usuarioLogado.EhFuncionarioDoCrea ? ConfigurarFiltrosRelatorio(viewModel, new EmissorDeRelatorio("Processo/AutoInfracao/PrazoRelatoProcessoAI")) : null;
        }

        public EmissorDeRelatorio EmitirRelatorioPrazoRelatoInstrucaoTecnica(RelatorioInstrucaoTecnicaProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var relatorio = new EmissorDeRelatorio("Processo/AutoInfracao/PrazoInstrucaoTecnicaProcessoAI");

            if (viewModel.DataInicial.HasValue)
                relatorio.AdicionarParametro("dataInicio", viewModel.DataInicial.Value.Date.ToString("yyyy-MM-dd"));
            if (viewModel.DataFinal.HasValue)
                relatorio.AdicionarParametro("dataFim", $"{viewModel.DataFinal.Value.Date:yyyy-MM-dd} 23:59:59.257");
            if (viewModel.AnalistaTecnicoPessoaID.HasValue)
                relatorio.AdicionarParametro("analistaTecnicoPessoaID", viewModel.AnalistaTecnicoPessoaID.ToString());
            if (viewModel.NivelInstancia.HasValue)
                relatorio.AdicionarParametro("nivelID", ((int)viewModel.NivelInstancia).ToString());
            if (viewModel.SituacaoProcesso.HasValue)
                relatorio.AdicionarParametro("situacaoValorID", ((int)viewModel.SituacaoProcesso).ToString());
            if (viewModel.ProcessoInstanciaID.HasValue)
                relatorio.AdicionarParametro("processoAIInstanciaJulgadoraID", viewModel.ProcessoInstanciaID.ToString());

            return relatorio;
        }

        private EmissorDeRelatorio ConfigurarFiltrosRelatorio(ProcessoAIRelatadoViewModel viewModel, EmissorDeRelatorio relatorio)
        {
            if (viewModel.DataInicial.HasValue)
                relatorio.AdicionarParametro("dataInicio", viewModel.DataInicial.Value.Date.ToString("yyyy-MM-dd"));
            if (viewModel.DataFinal.HasValue)
                relatorio.AdicionarParametro("dataFim", viewModel.DataFinal.Value.Date.ToString("yyyy-MM-dd"));
            if (viewModel.RelatorPessoaID.HasValue)
                relatorio.AdicionarParametro("pessoaRelatorID", viewModel.RelatorPessoaID.ToString());
            if (viewModel.NivelInstancia.HasValue)
                relatorio.AdicionarParametro("nivelID", ((int)viewModel.NivelInstancia).ToString());
            if (viewModel.SituacaoProcesso.HasValue)
                relatorio.AdicionarParametro("situacaoValorID", ((int)viewModel.SituacaoProcesso).ToString());
            if (viewModel.ProcessoInstanciaID.HasValue)
                relatorio.AdicionarParametro("processoAIInstanciaJulgadoraID", viewModel.ProcessoInstanciaID.ToString());

            return relatorio;

        }

        public AlterarModalidadeProcessoAIViewModel AlterarModalidade(AlterarModalidadeProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AlterarModalidade(Mapper.Map<ProcessoAutoInfracao>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public AlterarSituacaoJulgamentoProcessoAIViewModel AlterarSituacaoPenalidadeJulgamento(AlterarSituacaoJulgamentoProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AlterarSituacaoPenalidadeJulgamento(Mapper.Map<ProcessoAIJulgamento>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public InstruirProcessoAIViewModel ObterParaInstruir(int processoAutoInfracaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterParaInstruir(processoAutoInfracaoID, usuarioLogado);

            var viewModel = Mapper.Map<InstruirProcessoAIViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public List<Select2> ObterAnalistaRelatoresDiligenciaImpedimentoEmProcessoAutoInfracaoSelect2(ESituacaoProcessoAutoInfracao situacao)
        {
            return _repository.ObterAnalistaRelatoresDiligenciaImpedimentoEmProcessoAutoInfracao(situacao).Select(p => new Select2(p.PessoaID, p.Nome)).ToList();
        }

        public InstruirProcessoAIViewModel InstruirRelato(InstruirProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InstruirRelato(viewModel.ProcessoAutoInfracaoID, Mapper.Map<ProcessoAIJulgamentoInstrucaoTecnica>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public InstruirProcessoAIViewModel InstruirEnviandoParaRelato(InstruirProcessoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InstruirEnviandoParaRelato(viewModel.ProcessoAutoInfracaoID, Mapper.Map<ProcessoAIJulgamentoInstrucaoTecnica>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}