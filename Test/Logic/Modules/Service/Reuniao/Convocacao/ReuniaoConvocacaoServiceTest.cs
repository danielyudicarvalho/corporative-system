namespace Test.Logic.Modules.Service.Reuniao.Convocacao
{
    using global::Domain.Logic.Entities.Reuniao.Convocacao;
    using global::Domain.Logic.Interfaces.Infra.Architecture;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.Reuniao.Convocacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Reuniao.Pauta;
    using global::Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Reuniao.Convocacao;
    using global::Domain.Logic.Services.Reuniao.Convocacao;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public partial class ReuniaoConvocacaoServiceTest : BaseServiceTest
    {
        private readonly IReuniaoConvocacaoService _service;
        private readonly Mock<IReuniaoConvocacaoRepository> _repository;
        private readonly Mock<IReuniaoPautaRepository> _pautaRepository;
        private readonly Mock<IConselheiroRepository> _conselheiroRepository;
        private readonly Mock<IPessoaFisicaRepository> _pessoaFisicaRepository;
        private readonly Mock<IPessoaAreaRepository> _pessoaAreaRepository;
        private readonly Mock<IEnviarEmail> _enviarEmail;
        private readonly Mock<INotificacaoService> _notificacaoService;

        public ReuniaoConvocacaoServiceTest()
        {
            _repository = new Mock<IReuniaoConvocacaoRepository>();
            _pautaRepository = new Mock<IReuniaoPautaRepository>();
            _conselheiroRepository = new Mock<IConselheiroRepository>();
            _pessoaFisicaRepository = new Mock<IPessoaFisicaRepository>();
            _pessoaAreaRepository = new Mock<IPessoaAreaRepository>();
            _enviarEmail = new Mock<IEnviarEmail>();
            _notificacaoService = new Mock<INotificacaoService>();

            _repository.Setup(_ => _.Inserir(It.IsAny<ReuniaoConvocacao>())).Returns(true);
            _repository.Setup(_ => _.Atualizar(It.IsAny<ReuniaoConvocacao>())).Returns(true);

            _service = new ReuniaoConvocacaoService(_repository.Object, _pautaRepository.Object, _conselheiroRepository.Object, _pessoaFisicaRepository.Object, _enviarEmail.Object,
                _notificacaoService.Object, _pessoaAreaRepository.Object);
        }
    }
}