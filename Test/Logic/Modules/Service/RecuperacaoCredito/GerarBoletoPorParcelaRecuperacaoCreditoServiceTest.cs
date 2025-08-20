namespace Test.Logic.Modules.Service.RecuperacaoCredito
{
    using Builders.Financeiro;
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Service.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Services.RecuperacaoCredito;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class GerarBoletoPorParcelaRecuperacaoCreditoServiceTest
    {
        private readonly IParcelamentoRecuperacaoCreditoService _service;
        private Mock<IRecuperacaoCreditoRepository> _repository;
        private Mock<ICriterioCobrancaRepository> _criterioCobrancaRepository;
        private Mock<IFeriadoRepository> _feriadoRepository;
        private Mock<IBoletoService> _boletoService;
        private readonly UsuarioLogado _usuarioLogado;

        public GerarBoletoPorParcelaRecuperacaoCreditoServiceTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "94235276808", Email = "email@gmail.com", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };
            _repository = new Mock<IRecuperacaoCreditoRepository>();
            _criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>();
            _feriadoRepository = new Mock<IFeriadoRepository>();
            _boletoService = new Mock<IBoletoService>();

            _repository.Setup(_ => _.Atualizar(It.IsAny<RecuperacaoCredito>())).Returns(true);

            _boletoService.Setup(_ => _.ObterOuGerarBoletoParaImpressaoBloqueandoImpressaoManutencao(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(new Boleto());
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today);

            _service = new ParcelamentoRecuperacaoCreditoService(_repository.Object, _criterioCobrancaRepository.Object, _feriadoRepository.Object, _boletoService.Object);
        }

        [Test]
        public void Dado_Gerar_Boleto_Por_Parcela_Em_Que_A_Recuperação_De_Crédito_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Gerar_Boleto_Por_Parcela()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var recuperacaoCredito = _service.GerarBoletoPorParcela(1, 1, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Boleto_Por_Parcela_Realizado_O_Método_ObterOuGerarBoletoParaImpressaoBloqueandoImpressaoManutencao_Da_Service_Do_Boleto_Deve_Ser_Executado()
        {
            var recuperacaoCredito = RecuperacaoCreditoValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);

            recuperacaoCredito = _service.GerarBoletoPorParcela(recuperacaoCredito.RecuperacaoCreditoID, recuperacaoCredito.ParcelasAtivas.First().NumeroParcela, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            _boletoService.Verify(_ => _.ObterOuGerarBoletoParaImpressaoBloqueandoImpressaoManutencao(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }

        private RecuperacaoCredito RecuperacaoCreditoValida()
        {
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .Criar();
            var parcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComDataVencimento(Today)
                .ComNumeroParcela(1)
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .AdicionarGuia(guia)
                .Criar();
            var recuperacaoCredito = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .AdicionarParcela(parcela)
                .Criar();

            parcela.RecuperacaoCredito = recuperacaoCredito;
            parcela.RecuperacaoCreditoID = recuperacaoCredito.RecuperacaoCreditoID;
            return recuperacaoCredito;
        }
    }
}