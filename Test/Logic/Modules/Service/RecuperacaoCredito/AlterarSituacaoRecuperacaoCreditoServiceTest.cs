namespace Test.Logic.Modules.Service.RecuperacaoCredito
{
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Repository.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Service.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Services.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Poco.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using Test.Logic.Builders.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    public class AlterarSituacaoRecuperacaoCreditoServiceTest
    {
        private readonly IRecuperacaoCreditoService _service;
        private Mock<IRecuperacaoCreditoRepository> _repository;
        private readonly UsuarioLogado _usuarioLogado;
        private readonly Mock<ITramitarProcessoAdministrativoService> tramitarProcessoService;

        public AlterarSituacaoRecuperacaoCreditoServiceTest()
        {

            tramitarProcessoService = new Mock<ITramitarProcessoAdministrativoService>();
            tramitarProcessoService.Setup(x => x.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo().Criar());

            _usuarioLogado = new UsuarioLogado { CPF = "94235276808", Email = "email@gmail.com", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };
            _repository = new Mock<IRecuperacaoCreditoRepository>();

            _repository.Setup(_ => _.Atualizar(It.IsAny<RecuperacaoCredito>())).Returns(true);

            _service = new RecuperacaoCreditoService(_repository.Object, null, null, null, null, null,tramitarProcessoService.Object);
        }

        [Test]
        public void Dado_Encaminhar_Para_Dívida_Ativa_Em_Que_A_Recuperação_De_Crédito_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Encaminhar_Para_Dívida()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var recuperacaoCredito = _service.EncaminharParaDividaAtiva(1, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Encaminhar_Para_Dívida_Ativa_Em_Que_A_Recuperação_De_Crédito_Esteja_Valida_Deve_Permitir_Encaminhar_Para_Dívida()
        {
            var processoAdm = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComAreaAtualID(EArea.ÁREA_DE_DÍVIDA_ATIVA)
                .Criar();

            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(-2))
                .ComNumeroParcela(1)
                .ComRecuperacaoCreditoParcelaID(1)
                .ComValor(150)
                .Criar();
            var recuperacaoCredito = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComProcessoAdministrativo(processoAdm)
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Dívida_Ativa)
                .AdicionarParcela(recuperacaoParcela)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);

            recuperacaoCredito = _service.EncaminharParaDividaAtiva(1, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            
        }

        [Test]
        public void Ao_Encaminhar_Para_Dívida_Ativa_Em_Que_O_Processo_Não_Esteja_Na_ÁREA_Da_Dívida_Deve_Invocar_O_Método_Tramitar()
        {
            var processoAdm = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComAreaAtualID(EArea.ÁREA_DE_REGISTRO_E_CADASTRO)
                .Criar();

            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(-2))
                .ComNumeroParcela(1)
                .ComRecuperacaoCreditoParcelaID(1)
                .ComValor(150)
                .Criar();
            var recuperacaoCredito = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComProcessoAdministrativo(processoAdm)
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Dívida_Ativa)
                .AdicionarParcela(recuperacaoParcela)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);

            recuperacaoCredito = _service.EncaminharParaDividaAtiva(1, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            
            tramitarProcessoService.Verify(x=>x.Tramitar(It.IsAny<ProcessoAdmTramitar>(),It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }
    }
}