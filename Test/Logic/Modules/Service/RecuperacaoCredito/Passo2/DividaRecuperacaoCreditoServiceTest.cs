namespace Test.Logic.Modules.Service.RecuperacaoCredito.Passo2
{
    using Builders.Fiscalizacao.Ficha;
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Service.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Services.RecuperacaoCredito.Passo2;
    using Moq;
    using NUnit.Framework;
    using System;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaRecuperacaoCreditoServiceTest
    {
        private readonly IDividaRecuperacaoCreditoService _service;
        private readonly Mock<IRecuperacaoCreditoRepository> _repository;
        private readonly Mock<ICriterioCobrancaRepository> _criterioCobrancaRepository;
        private readonly Mock<IPenalidadeRepository> _penalidadeRepository;
        private readonly Mock<IINPCRepository> _inpcRepository;
        private readonly UsuarioLogado _usuarioLogado;
        private readonly DateTime _dataLimiteDebito = new DateTime(2018, (int)EMes.DEZEMBRO, 31);

        public DividaRecuperacaoCreditoServiceTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "94235276808", Email = "email@gmail.com", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };
            _repository = new Mock<IRecuperacaoCreditoRepository>();
            _criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>();
            _penalidadeRepository = new Mock<IPenalidadeRepository>();
            _inpcRepository = new Mock<IINPCRepository>();
            var configuracaoModuloRepository = new Mock<IConfiguracaoModuloRepository>();

            ConfigurarMock();

            _service = new DividaRecuperacaoCreditoService(_repository.Object, _criterioCobrancaRepository.Object, _penalidadeRepository.Object, _inpcRepository.Object, configuracaoModuloRepository.Object);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_Em_Que_A_Recuperação_De_Crédito_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Salvar_Dados_Passo_2()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            var recuperacaoCredito = _service.SalvarDadosPasso2(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Processo_AI_Em_Que_O_Processo_Já_Esteja_Sendo_Utilizado_Por_Outra_RC_Ativa_Não_Deve_Permitir_Salvar_Dados_Passo_2_Termo_Confissão()
        {
            var recuperacaoCredito = RecuperacaoCreditoValida();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            recuperacaoCredito = _service.SalvarDadosPasso2(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        private RecuperacaoCredito RecuperacaoCreditoTela()
        {
            var dataCelebracao = _dataLimiteDebito.AddDays(-30);
            var valorParcelaTermo = 100;
            var parcela1 = RecuperacaoCreditoParcelaTermoBuilder
                .CriarUmaNovaRecuperacaoCreditoParcelaTermo()
                .ComDataVencimento(dataCelebracao.AddDays(30))
                .ComNumero(11)
                .ComValorINPC(10)
                .ComValorJurosMora(20)
                .ComValorAtualDevido(valorParcelaTermo + 10 + 20)
                .Criar();
            var parcela2 = RecuperacaoCreditoParcelaTermoBuilder
                .CriarUmaNovaRecuperacaoCreditoParcelaTermo()
                .ComDataVencimento(dataCelebracao.AddDays(60))
                .ComNumero(12)
                .ComValorINPC(5)
                .ComValorJurosMora(10)
                .ComValorAtualDevido(valorParcelaTermo + 5 + 10)
                .Criar();
            return RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComRecuperacaoCreditoID(1)
                .ComNumeroTermo($"{Today.Year}{Guid.NewGuid().GetHashCode()}")
                .ComValorTermoCelebrado(1200)
                .ComDataCelebracaoTermo(dataCelebracao)
                .ComQuantidadeTotalParcelasPagasTermo(10)
                .ComQuantidadeTotalParcelasTermo(12)
                .ComValorParcelaTermo(100)
                .ComProcessoAINumero($"{Today.Year}{Guid.NewGuid().GetHashCode()}")
                .ComValorDevido(1200)
                .ComProcessoAIDataUltimoJulgamento(_dataLimiteDebito.AddDays(-30))
                .AdicionarParcelaTermoConfissao(parcela1)
                .AdicionarParcelaTermoConfissao(parcela2)
                .Criar();
        }
        private RecuperacaoCredito RecuperacaoCreditoValida()
        {
            var calendario = RecuperacaoCreditoCalendarioBuilder
                .CriarUmaNovaRecuperacaoCreditoCalendarioBuilder()
                .ComDataLimiteDebito(_dataLimiteDebito)
                .Criar();
            return RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.PENDENTE)
                .ComRecuperacaoCreditoID(1)
                .ComPasso(EPassoRecuperacaoCredito.Passo_2________Dívida)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Dívida_Ativa)
                .ComRecuperacaoCreditoCalendario(calendario)
                .Criar();
        }
        private void ConfigurarMock()
        {
            _repository.Setup(_ => _.Atualizar(It.IsAny<RecuperacaoCredito>())).Returns(true);

            var penalidade = PenalidadeBuilder
                .CriarUmaNovaPenalidade()
                .ComPenalidadeID(Guid.NewGuid().GetHashCode())
                .ComNome("Penalidade")
                .ComSituacao(ESituacao.ATIVO)
                .ComTipoCriterioCobrancaMaximoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF.Multa________PF________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaMaximoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaMinimoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF.Multa________PF________Alínea_A________Grau_Mínimo)
                .ComTipoCriterioCobrancaMinimoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Mínimo)
                .Criar();
            _penalidadeRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(penalidade);
        }
    }
}