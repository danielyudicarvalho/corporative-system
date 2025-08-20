namespace Test.Logic.Modules.Service.Reuniao.Pauta.Configurador
{
    using global::Domain.Logic.Entities.Reuniao.Pauta;
    using global::Domain.Logic.Interfaces.Repository.Modules.Reuniao.Pauta;
    using global::Domain.Logic.Interfaces.Service.Modules.Reuniao.Pauta;
    using global::Domain.Logic.Services.Reuniao.Pauta;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public partial class ReuniaoConfiguradorPautaServiceTest : BaseServiceTest
    {
        private readonly IReuniaoConfiguradorPautaService _service;
        private readonly Mock<IReuniaoConfiguradorPautaRepository> _repository;

        public ReuniaoConfiguradorPautaServiceTest()
        {
            _repository = new Mock<IReuniaoConfiguradorPautaRepository>();

            _repository.Setup(_ => _.Inserir(It.IsAny<ReuniaoConfiguradorPauta>())).Returns(true);
            _repository.Setup(_ => _.Atualizar(It.IsAny<ReuniaoConfiguradorPauta>())).Returns(true);

            _service = new ReuniaoConfiguradorPautaService(_repository.Object);
        }
    }
}