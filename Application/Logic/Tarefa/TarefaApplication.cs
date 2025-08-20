namespace Application.Logic.Tarefa
{
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using global::AutoMapper;
    using System.Collections.Generic;
    using System.Linq;
    using Architecture;
    using Application.ViewModel.Tarefa;
    using Application.Interfaces.Modules.Administracao;
    using Application.Interfaces.Modules.Cadastro.Arquivo;
    using Application.Interfaces.Modules.Tarefa;
    using Application.ViewModel.Administracao.Servico;
    using Application.ViewModel.Tarefa.Anotacao;
    using Application.ViewModel.Tarefa.Apontamento;
    using Application.ViewModel.Tarefa.Classificacao;
    using Application.ViewModel.Tarefa.Visualizar;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Tarefa;
    using Domain.Logic.Interfaces.Service.Modules.Tarefa;
    using Domain.Logic.Entities.Tarefa;
    public class TarefaApplication : BaseApplication<Tarefa>, ITarefaApplication
    {
        private readonly ITarefaRepository _repository;
        private readonly IServicoRepository _servicoRepository;
        private readonly ITarefaService _service;
        private readonly IAnexoApplication _anexoApplication;
        private readonly IVersaoApplication _versaoApp;
        private readonly IUsuarioRepository _usuarioRepository;
        public TarefaApplication(ITarefaService service, ITarefaRepository repository, IServicoRepository servicoRepository, IAnexoApplication anexoApplication, IVersaoApplication versaoApp, IUsuarioRepository usuarioRepository)
        {
            _repository = repository;
            _service = service;
            _servicoRepository = servicoRepository;
            _anexoApplication = anexoApplication;
            _versaoApp = versaoApp;
            _usuarioRepository = usuarioRepository;
        }

        public TarefaViewModel Inserir(TarefaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Inserir(Mapper.Map<Tarefa>(viewModel), nomeBanco, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public AutorizacaoApontamentoViewModel Autorizar(AutorizacaoApontamentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Autorizar(viewModel.TarefaID, (ESituacaoAcaoApontamento)viewModel.SituacaoValorAcaoID, viewModel.Descricao, usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public VisualizarTarefaViewModel Cancelar(int tarefaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Cancelar(tarefaID, usuarioLogado);

            if (Entidade.EhValido) return ConfigurarVisualizacao();

            var viewModel = new VisualizarTarefaViewModel { EhValido = false };
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public AtribuirApontamentoViewModel Atribuir(AtribuirApontamentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Atribuir(viewModel.TarefaID, viewModel.UsuarioID, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public TransferirApontamentoViewModel Transferir(TransferirApontamentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Transferir(viewModel.TarefaID, viewModel.AreaID ?? 0,viewModel.ServicoID, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public IterarApontamentoViewModel Inteirar(IterarApontamentoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Inteirar(Mapper.Map<Apontamento>(viewModel), nomeBanco, usuarioLogado);
            viewModel.EncerrouTarefa = Entidade.SituacaoValorID == ESituacaoTarefa.ENCERRADA;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public VisualizarTarefaViewModel ObterParaVisualizarPeloInteressado(int tarefaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterParaVisualizarPeloInteressado(tarefaID, usuarioLogado);

            if (Entidade.EhValido) return ConfigurarVisualizacao();

            var viewModel = new VisualizarTarefaViewModel { EhValido = false };
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarTarefaViewModel ObterPorIDParaVisualizar(int tarefaID)
        {
            Entidade = _repository.ObterPorTarefaID(tarefaID);

            return ConfigurarVisualizacao();
        }

        public VisualizarTarefaViewModel ObterParaInteragir(int tarefaID, UsuarioLogado usuarioLogado)
        {
            var viewModel = ObterPorIDParaVisualizar(tarefaID);

            viewModel.UsuarioLogado = usuarioLogado;

            if (!viewModel.EhValido || Entidade.UltimoApontamento == null) return viewModel;

            viewModel.PodeAlterarServico = Entidade.UltimoApontamento.PodeInteragir(usuarioLogado);
            viewModel.PodeInteragir = Entidade.UltimoApontamento.PodeInteragir(usuarioLogado);
            viewModel.PodeAutorizar = Entidade.UltimoApontamento.PodeAutorizar(usuarioLogado);
            viewModel.PodeAtribuir = Entidade.UltimoApontamento.PodeAtribuir(usuarioLogado);

            return viewModel;
        }

        public int QuantidadeSolicitacaoConcluidaUsuario(int usuarioID)
        {
            return _repository.QuantidadeSolicitacaoConcluidaUsuario(usuarioID);
        }

        public int QuantidadeOcorrenciaPendenteArea(int usuarioID)
        {
            return _repository.QuantidadeOcorrenciaPendenteArea(usuarioID);
        }

        public int QuantidadeOcorrenciaPendenteUsuario(int usuarioID)
        {
            return _repository.QuantidadeOcorrenciaPendenteUsuario(usuarioID);
        }

        public EmissorDeRelatorio EmitirRelatorioTarefa(int tarefaID)
        {
            var relatorio = new EmissorDeRelatorio();
            relatorio.AdicionarParametro("TarefaID", tarefaID.ToString());
            relatorio.Formato = EFormatoImpressao.PDF;
            relatorio.Arquivo = "Tarefa/Tarefa";
            return relatorio;
        }

        public EmissorDeRelatorio EmitirRelatorioApontamento(UsuarioLogado usuarioLogado)
        {
            var relatorio = new EmissorDeRelatorio();
            relatorio.AdicionarParametro("usuarioID", usuarioLogado.UsuarioID.ToString());
            relatorio.Formato = EFormatoImpressao.PDF;
            relatorio.Arquivo = "Tarefa/ApontamentoUsuario";
            return relatorio;
        }

        private VisualizarTarefaViewModel ConfigurarVisualizacao()
        {
            var viewModel = Mapper.Map<VisualizarTarefaViewModel>(Entidade);
            if (viewModel == null) return null;

            viewModel.Anexo.Anexos =
                _anexoApplication.ObterSumarioPorChaveENomeTabela(viewModel.TarefaID, typeof(Tarefa).FullName);

            foreach (var apontamento in viewModel.Apontamentos)
                apontamento.Anexo.Anexos = _anexoApplication.ObterSumarioPorChaveENomeTabela(apontamento.ApontamentoID, typeof(Apontamento).FullName);

            foreach (var anotacao in viewModel.Anotacoes)
            {
                if (string.IsNullOrEmpty(anotacao.UsuarioResponsavel))
                    anotacao.UsuarioResponsavel = _usuarioRepository.ObterPorID(anotacao.UsuarioResponsavelID)?.Nome;
                if (anotacao.VersaoID.HasValue && anotacao.Versao != null)
                    anotacao.Versao = _versaoApp.ObterPorID(anotacao.VersaoID.Value);
            }

            foreach (var classificacao in viewModel.Classificacoes.Where(x => string.IsNullOrEmpty(x.UsuarioCadastro)))
                classificacao.UsuarioCadastro = _usuarioRepository.ObterPorID(classificacao.UsuarioCadastroID)?.Nome;

            return viewModel;
        }

        public bool PodeAlterarServico(int tarefaID, UsuarioLogado usuarioLogado)
        {
            return _service.PodeAlterarServico(tarefaID, usuarioLogado);
        }

        public AlterarServicoTarefaApontamentoViewModel ObterParaAlterarServico(int tarefaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _repository.ObterPorID(tarefaID);

            var viewModel = new AlterarServicoTarefaApontamentoViewModel
            {
                TarefaID = tarefaID,
                Servicos = Mapper.Map<List<ServicoViewModel>>(_servicoRepository.ObterServicosPorAreaTarefa(Entidade.AreaDestinoID, Entidade.EhOrigemExterna, Entidade.AreaOrigemID, usuarioLogado.UsuarioID))
            };

            viewModel.Servicos = viewModel.Servicos.Where(x => x.ServicoID != Entidade.ServicoID).ToList();
            return viewModel;
        }

        public TarefaClassificacaoViewModel Classificar(TarefaClassificacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Classificar(Mapper.Map<TarefaClassificacao>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            return viewModel;
        }

        public TarefaAnotacaoViewModel Anotar(TarefaAnotacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Anotar(Mapper.Map<TarefaAnotacao>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            return viewModel;
        }

        public AlterarServicoTarefaApontamentoViewModel AlterarServico(AlterarServicoTarefaApontamentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AlterarServico(viewModel.TarefaID, viewModel.ServicoID ?? 0, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;

        }
    }
}