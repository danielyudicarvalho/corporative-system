namespace Domain.Logic.Services.Tarefa
{
    using ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Architecture;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Tarefa;
    using Entities.Tarefa;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Tarefa;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    public partial class TarefaService : BaseService<Tarefa>, ITarefaService
    {
        private readonly IServicoRepository servicoRepository;
        private readonly IUsuarioRepository usuarioRepository;
        private readonly IFeriadoRepository feriadoRepository;
        private readonly IAnexoService anexoService;

        public TarefaService(ITarefaRepository repository, IServicoRepository servicoRepository, IUsuarioRepository usuarioRepository, IFeriadoRepository feriadoRepository, IAnexoService anexoService) : base(repository)
        {
            this.servicoRepository = servicoRepository;
            this.usuarioRepository = usuarioRepository;
            this.feriadoRepository = feriadoRepository;
            this.anexoService = anexoService;
        }

        private Tarefa ObterPorID(int tarefaID)
        {
            var tarefa = _repository.ObterPorID(tarefaID);
            if (tarefa != null) return tarefa;

            tarefa = new Tarefa();
            tarefa.AdicionarQuebraDeRegra("Não foi possível obter a tarefa!");
            return tarefa;
        }

        public Tarefa ObterParaVisualizarPeloInteressado(int tarefaID, UsuarioLogado usuarioLogado)
        {
            var tarefa = ObterPorID(tarefaID);

            if (!tarefa.EhValido) return tarefa;

            tarefa.VerificaSePodeVisualizar(usuarioLogado);

            if (!tarefa.EhValido) return tarefa;

            MarcarTarefaEncerradaComoLida(tarefa,usuarioLogado);

            return tarefa;
        }

        private void MarcarTarefaEncerradaComoLida(Tarefa tarefa, UsuarioLogado usuarioLogado)
        {
            if (tarefa.EncerradaLida) return;

            if (tarefa.SituacaoValorID != ESituacaoTarefa.ENCERRADA && tarefa.UsuarioCadastroID != usuarioLogado.UsuarioID) return;

            tarefa.EncerradaLida = true;
            _repository.Atualizar(tarefa);
        }
    }
}