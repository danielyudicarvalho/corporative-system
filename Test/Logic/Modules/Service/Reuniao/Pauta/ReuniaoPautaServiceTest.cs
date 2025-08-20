namespace Test.Logic.Modules.Service.Reuniao.Pauta
{
    using global::Domain.Logic.Entities.Reuniao.Pauta;
    using global::Domain.Logic.Interfaces.Repository.Modules.Atendimento.Processo;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Reuniao.Agenda;
    using global::Domain.Logic.Interfaces.Repository.Modules.Reuniao.Pauta;
    using global::Domain.Logic.Interfaces.Service.Modules.Reuniao.Pauta;
    using global::Domain.Logic.Services.Reuniao.Pauta;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public partial class ReuniaoPautaServiceTest : BaseServiceTest
    {
        private readonly IReuniaoPautaService _service;
        private readonly Mock<IReuniaoPautaRepository> _repository;
        private readonly Mock<IAgendaReuniaoRepository> _agendaReuniaoRepository;
        private readonly Mock<IReuniaoConfiguradorPautaRepository> _configuradorPautaRepository;
        private readonly Mock<IProcessoAtendimentoRepository> _processoAtendimentoRepository;
        private readonly Mock<IProcessoAutoInfracaoRepository> _processoAutoInfracaoRepository;

        public ReuniaoPautaServiceTest()
        {
            _repository = new Mock<IReuniaoPautaRepository>();
            _agendaReuniaoRepository = new Mock<IAgendaReuniaoRepository>();
            _configuradorPautaRepository = new Mock<IReuniaoConfiguradorPautaRepository>();
            _processoAtendimentoRepository = new Mock<IProcessoAtendimentoRepository>();
            _processoAutoInfracaoRepository = new Mock<IProcessoAutoInfracaoRepository>();

            _repository.Setup(_ => _.Inserir(It.IsAny<ReuniaoPauta>())).Returns(true);
            _repository.Setup(_ => _.Atualizar(It.IsAny<ReuniaoPauta>())).Returns(true);

            _service = new ReuniaoPautaService(_repository.Object, _agendaReuniaoRepository.Object, _configuradorPautaRepository.Object, _processoAtendimentoRepository.Object, _processoAutoInfracaoRepository.Object);
        }
    }
}