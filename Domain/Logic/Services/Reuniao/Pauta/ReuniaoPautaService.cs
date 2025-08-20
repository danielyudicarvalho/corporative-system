namespace Domain.Logic.Services.Reuniao.Pauta
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Reuniao.Pauta;
    using Interfaces.Repository.Modules.Atendimento.Processo;
    using Interfaces.Repository.Modules.Processo.AutoInfracao;
    using Interfaces.Repository.Modules.Reuniao.Agenda;
    using Interfaces.Repository.Modules.Reuniao.Pauta;
    using Interfaces.Service.Modules.Reuniao.Pauta;
    using System.Linq;
    public partial class ReuniaoPautaService : BaseService<ReuniaoPauta>, IReuniaoPautaService
    {
        private new readonly IReuniaoPautaRepository _repository;
        private readonly IAgendaReuniaoRepository _agendaReuniaoRepository;
        private readonly IReuniaoConfiguradorPautaRepository _configuradorPautaRepository;
        private readonly IProcessoAtendimentoRepository _processoAtendimentoRepository;
        private readonly IProcessoAutoInfracaoRepository _processoAutoInfracaoRepository;

        public ReuniaoPautaService(IReuniaoPautaRepository repository, IAgendaReuniaoRepository agendaReuniaoRepository, IReuniaoConfiguradorPautaRepository configuradorPautaRepository,
            IProcessoAtendimentoRepository processoAtendimentoRepository, IProcessoAutoInfracaoRepository processoAutoInfracaoRepository) : base(repository)
        {
            _repository = repository;
            _agendaReuniaoRepository = agendaReuniaoRepository;
            _configuradorPautaRepository = configuradorPautaRepository;
            _processoAtendimentoRepository = processoAtendimentoRepository;
            _processoAutoInfracaoRepository = processoAutoInfracaoRepository;
        }

        public ReuniaoPauta Inserir(int agendaReuniaoID, UsuarioLogado usuarioLogado)
        {
            var pauta = new ReuniaoPauta(_agendaReuniaoRepository.ObterPorID(agendaReuniaoID), usuarioLogado.UsuarioID);

            pauta.ValidarAgenda();
            if (!pauta.EhValido) return pauta;

            if (_repository.ExisteAtivoPorAgendaReuniao(agendaReuniaoID))
            {
                pauta.AdicionarQuebraDeRegra("Já existe uma pauta cadastrada para esta Agenda!");
                return pauta;
            }

            pauta.AdicionarItensDoConfigurador(_configuradorPautaRepository.ObterPaisAtivosPorFinalidade(pauta.Agenda.FinalidadeValorID).ToList(), usuarioLogado.UsuarioID);
            if (!pauta.EstadoValido()) return pauta;

            if (_repository.Inserir(pauta))
                pauta.AdicionarMensagemDeSucesso($"Pauta da {pauta.Agenda.ObterDescricao()} cadastrada com sucesso!");
            else
                pauta.AdicionarQuebraDeRegra($"Não foi possível cadastrar a pauta da {pauta.Agenda.ObterDescricao()}!");

            return pauta;
        }

        public ReuniaoPauta Cancelar(int reuniaoPautaID, UsuarioLogado usuarioLogado)
        {
            var pauta = ObterPorID(reuniaoPautaID);
            if (!pauta.EhValido) return pauta;

            pauta.Cancelar(usuarioLogado.UsuarioID);
            if (!pauta.EhValido) return pauta;

            if (_repository.Atualizar(pauta))
                pauta.AdicionarMensagemDeSucesso("Pauta cancelada com sucesso!");
            else
                pauta.AdicionarQuebraDeRegra("Não foi possível cancelar a pauta!");

            return pauta;
        }

        public ReuniaoPauta ObterPorID(int reuniaoPautaID)
        {
            var pauta = _repository.ObterPorID(reuniaoPautaID);
            if (pauta != null) return pauta;

            pauta = new ReuniaoPauta();
            pauta.AdicionarQuebraDeRegra("Não foi possível localizar a pauta!");
            return pauta;
        }
    }
}