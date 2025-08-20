namespace Test.Logic.Modules.Service.Cadastro.Calendario
{
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Calendario;
    using global::Domain.Logic.Services.Cadastro.Calendario;
    using Moq;
    using NUnit.Framework;


    [TestFixture]
    public partial class CalendarioTest
    {
        private readonly Mock<ICalendarioRepository> repository;
        private readonly ICalendarioService service;
        private readonly UsuarioLogado usuarioLogado = new UsuarioLogado {UsuarioID = 6565, Nome = "Teste"};
        public CalendarioTest()
        {
            repository = new Mock<ICalendarioRepository>();
            repository.Setup(x => x.Inserir(It.IsAny<global::Domain.Logic.Entities.Cadastro.Calendario.Calendario>())).Returns(true);
            repository.Setup(x => x.Atualizar(It.IsAny<global::Domain.Logic.Entities.Cadastro.Calendario.Calendario>())).Returns(true);
            service = new CalendarioService(repository.Object);
        }
    }
}
