namespace Test.Logic.Modules.Service.Receituario.Externa
{
    using global::Domain.Logic.Entities.Receituario.Externa;
    using global::Domain.Logic.Interfaces.Repository.Modules.Receiturario.Externa;
    using global::Domain.Logic.Interfaces.Service.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Service.Modules.Receiturario.Externa;
    using global::Domain.Logic.Services.Receiturario.Externa;
    using Moq;

    public class BaseReceitaAgroExternaServiceTest
    {
        protected readonly IReceitaAgroExternaService service;
        protected readonly Mock<IReceitaAgroExternaRepository> repository;
        protected readonly Mock<IUsuarioWbsService> usuarioWbsService;

        public BaseReceitaAgroExternaServiceTest()
        {
            repository = new Mock<IReceitaAgroExternaRepository>();
            usuarioWbsService = new Mock<IUsuarioWbsService>();
            ConfigurarMock();

            service = new ReceitaAgroExternaService(repository.Object, usuarioWbsService.Object);
        }

        private void ConfigurarMock()
        {
            repository.Setup(_ => _.Inserir(It.IsAny<ReceitaAgroExterna>())).Returns(true);
            repository.Setup(_ => _.Atualizar(It.IsAny<ReceitaAgroExterna>())).Returns(true);
        }
    }
}