namespace Test.Logic.Modules.Service.Art.Tos
{
    using global::Domain.Logic.Entities.Art.Tos;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Art.Tos;
    using global::Domain.Logic.Interfaces.Service.Modules.Art.Tos;
    using global::Domain.Logic.Services.Art.Tos;
    using Moq;

    public abstract class BaseDeParaTipoObraServicoArtTest
    {
        protected readonly Mock<ITipoObraServicoArtRepository> repository;
        protected UsuarioLogado usuarioLogado;
        protected readonly IDeParaTipoObraServicoArtService service;

        protected BaseDeParaTipoObraServicoArtTest()
        {
            usuarioLogado = new UsuarioLogado { UsuarioID = 1 };
            repository = new Mock<ITipoObraServicoArtRepository>();

            repository.Setup(x => x.Atualizar(It.IsAny<TipoObraServicoArt>())).Returns(true);

            service = new DeParaTipoObraServicoArtService(repository.Object);
        }
    }
}