namespace Test.Logic.Modules.Service.Financeiro.Anuidade
{
    using Moq;
    using NUnit.Framework;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Anuidade;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Services.Financeiro.Anuidade;
    using Test.Logic.Builders.Financeiro.Boleto;

    [TestFixture]
    public partial class GerarBoletoAnuidadeTest
    {
        private readonly Mock<ITituloFinanceiroRepository> repository;
        private readonly Mock<IBoletoService> boeltoService;
        private readonly IGerarBoletoAnuidadeService service;
        private readonly decimal valorAnuidae = 570.00m;
        private readonly UsuarioLogado usuarioLogado = new UsuarioLogado {UsuarioID = 1, GrupoAcessoID = EGrupoAcesso.CREA.ToInt32()};

        public GerarBoletoAnuidadeTest()
        {
            boeltoService = new Mock<IBoletoService>();
            repository = new Mock<ITituloFinanceiroRepository>();
            repository.Setup(x => x.Atualizar(It.IsAny<Titulo>())).Returns(true);
            boeltoService
                .Setup(b => b.ObterOuGerarBoletoParaImpressao(It.IsAny<int>(), It.IsAny<int>(),
                    It.IsAny<UsuarioLogado>())).Returns(BoletoBuilder.CriarUmNovoBoleto().ComSituacao(ESituacaoBoleto.PENDENTE).ComBoletoID(1).Criar());
            service = new GerarBoletoAnuidadeService(repository.Object,boeltoService.Object);
        }
    }
}
