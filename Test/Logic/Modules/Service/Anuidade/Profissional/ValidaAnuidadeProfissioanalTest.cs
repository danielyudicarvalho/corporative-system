namespace Test.Logic.Modules.Service.Anuidade.Profissional
{
    using System;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Factories.Cadastro.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Factories.Cadastro.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.Anuidade.Profissional;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade.Profissional;
    using global::Domain.Logic.Services.Anuidade.Profissional;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Test.Logic.Builders.RecuperacaoCredito;

    [TestFixture]
    public class ValidaAnuidadeProfissionalTest
    {
        private readonly Mock<IProfissionalSistemaRepository> _profissionalSistemaRepository;
        private readonly Mock<IAnuidadeProfissionalRepository> _anuidadeProfissionalRepository;
        private IValidaAnuidadeProfissionalService _validaAnuidadeProfissionalService;
        private readonly IProfissionalSistemaFactory _profissionalSistemaFactory;
        private const int ProfissionalID = 22;

        public ValidaAnuidadeProfissionalTest()
        {
            _profissionalSistemaRepository = new Mock<IProfissionalSistemaRepository>();
            _anuidadeProfissionalRepository = new Mock<IAnuidadeProfissionalRepository>();
            _profissionalSistemaFactory = new ProfissionalSistemaFactory(DateTime.Today.Year);
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Que_Não_Possui_Anuidade_Gerada_Retornar_Anuidade_Não_Gerada()
        {
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>()))
               .Returns(_profissionalSistemaFactory.ProfissionalSemAnuidade);

            _validaAnuidadeProfissionalService = new ValidaAnuidadeProfissionalService(_anuidadeProfissionalRepository.Object, _profissionalSistemaRepository.Object);

            var anuidade = _validaAnuidadeProfissionalService.Validar(ProfissionalID);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Com_A_Primeira_Anuidade_Em_Aberto_Retornar_Primeira_Anuidade_Aberta()
        {
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>()))
              .Returns(_profissionalSistemaFactory.ProfissionalComPrimeiraAnuidadeEmAberto);

            _validaAnuidadeProfissionalService = new ValidaAnuidadeProfissionalService(_anuidadeProfissionalRepository.Object, _profissionalSistemaRepository.Object);

            var anuidade = _validaAnuidadeProfissionalService.Validar(ProfissionalID);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Com_Anuidades_Em_Aberto_Retornar_Os_Exercicios_Abertos()
        {

            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComPessoaID(2)
                .ComDuasAnuidadesEmAberto(450m,DateTime.Today.Year,ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>()))
                  .Returns(profissional);

            _validaAnuidadeProfissionalService = new ValidaAnuidadeProfissionalService(_anuidadeProfissionalRepository.Object, _profissionalSistemaRepository.Object);

            var anuidade = _validaAnuidadeProfissionalService.Validar(ProfissionalID);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Com_Parcelamento_Em_Aberto_Retornar_Exercício_Do_Parcelamento_Aberto()
        {
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(_profissionalSistemaFactory.ProfissionalComPagamentoIniciadoEComParcelamentoEmAberto);

            _validaAnuidadeProfissionalService = new ValidaAnuidadeProfissionalService(_anuidadeProfissionalRepository.Object, _profissionalSistemaRepository.Object);

            var anuidade = _validaAnuidadeProfissionalService.Validar(ProfissionalID);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Com_Exercício_Em_Aberto_Retornar_Exercício_Aberto()
        {
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComPessoaID(2)
                .ComPrimeiraAnuidadeEmAberto(450m,DateTime.Today.Year,ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>()))
                .Returns(profissional);

            _validaAnuidadeProfissionalService = new ValidaAnuidadeProfissionalService(_anuidadeProfissionalRepository.Object, _profissionalSistemaRepository.Object);

            var anuidade = _validaAnuidadeProfissionalService.Validar(ProfissionalID);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Com_Exercício_Pago_E_Com_Recuperação_Crédito_De_Anuidade_Ativa_Sem_Pagamento_De_Nenhuma_Parcela_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComPessoaID(2)
                .ComAnuidadeDoExercicioQuitada(DateTime.Today.Year, 222, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(DateTime.Today.AddDays(15))
                .ComNumeroParcela(1)
                .ComRecuperacaoCreditoParcelaID(1)
                .ComValor(150)
                .Criar();

            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(DateTime.Today.AddDays(15))
                .ComNumeroParcela(2)
                .ComRecuperacaoCreditoParcelaID(2)
                .ComValor(150)
                .Criar();

            var recuperacao = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Anuidade)
                .ComTotalParcelas(2)
                .ComValorDevido(300)
                .AdicionarParcela(recuperacaoParcela)
                .AdicionarParcela(recuperacaoParcela2)
                .Criar();

            profissional.RecuperacoesCredito.Add(recuperacao);

            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>()))
                .Returns(profissional);

            _validaAnuidadeProfissionalService = new ValidaAnuidadeProfissionalService(_anuidadeProfissionalRepository.Object, _profissionalSistemaRepository.Object);

            var anuidade = _validaAnuidadeProfissionalService.Validar(ProfissionalID);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Com_Exercício_Pago_E_Com_Recuperação_Crédito_De_Anuidade_Ativa_Com_Parcela_Em_Atraso_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComPessoaID(2)
                .ComAnuidadeDoExercicioQuitada(DateTime.Today.Year, 222, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(DateTime.Today.AddMonths(-2))
                .ComNumeroParcela(1)
                .ComDataPagamento(DateTime.Today)
                .ComValorPago(150)
                .ComRecuperacaoCreditoParcelaID(1)
                .ComValor(150)
                .Criar();

            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(DateTime.Today.AddMonths(-1))
                .ComNumeroParcela(2)
                .ComRecuperacaoCreditoParcelaID(2)
                .ComValor(150)
                .Criar();

            var recuperacao = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Anuidade)
                .ComTotalParcelas(2)
                .ComValorDevido(300)
                .AdicionarParcela(recuperacaoParcela)
                .AdicionarParcela(recuperacaoParcela2)
                .Criar();

            profissional.RecuperacoesCredito.Add(recuperacao);

            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>()))
                .Returns(profissional);

            _validaAnuidadeProfissionalService = new ValidaAnuidadeProfissionalService(_anuidadeProfissionalRepository.Object, _profissionalSistemaRepository.Object);

            var anuidade = _validaAnuidadeProfissionalService.Validar(ProfissionalID);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Com_Exercício_Pago_E_Com_Recuperação_Crédito_De_Anuidade_Ativa_Com_Parcela_Em_Dia_Retornar_Valido()
        {
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComPessoaID(2)
                .ComAnuidadeDoExercicioQuitada(DateTime.Today.Year, 222, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(DateTime.Today.AddMonths(-2))
                .ComNumeroParcela(1)
                .ComDataPagamento(DateTime.Today)
                .ComValorPago(150)
                .ComRecuperacaoCreditoParcelaID(1)
                .ComValor(150)
                .Criar();

            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(DateTime.Today.AddMonths(1))
                .ComNumeroParcela(2)
                .ComRecuperacaoCreditoParcelaID(2)
                .ComValor(150)
                .Criar();

            var recuperacao = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Anuidade)
                .ComTotalParcelas(2)
                .ComValorDevido(300)
                .AdicionarParcela(recuperacaoParcela)
                .AdicionarParcela(recuperacaoParcela2)
                .Criar();

            profissional.RecuperacoesCredito.Add(recuperacao);

            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>()))
                .Returns(profissional);

            _validaAnuidadeProfissionalService = new ValidaAnuidadeProfissionalService(_anuidadeProfissionalRepository.Object, _profissionalSistemaRepository.Object);

            var anuidade = _validaAnuidadeProfissionalService.Validar(ProfissionalID);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Profissional_Dado_Um_Profissional_Com_Exercício_Pago_E_Com_Recuperação_Crédito_De_Anuidade_Quite_Retornar_Valido()
        {
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComPessoaID(2)
                .ComAnuidadeDoExercicioQuitada(DateTime.Today.Year, 222, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(DateTime.Today.AddMonths(-2))
                .ComNumeroParcela(1)
                .ComDataPagamento(DateTime.Today)
                .ComValorPago(150)
                .ComRecuperacaoCreditoParcelaID(1)
                .ComValor(150)
                .Criar();

            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(DateTime.Today.AddMonths(-1))
                .ComNumeroParcela(2)
                .ComDataPagamento(DateTime.Today)
                .ComValorPago(150)
                .ComRecuperacaoCreditoParcelaID(2)
                .ComValor(150)
                .Criar();

            var recuperacao = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Anuidade)
                .ComTotalParcelas(2)
                .ComValorDevido(300)
                .AdicionarParcela(recuperacaoParcela)
                .AdicionarParcela(recuperacaoParcela2)
                .Criar();

            profissional.RecuperacoesCredito.Add(recuperacao);

            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>()))
                .Returns(profissional);

            _validaAnuidadeProfissionalService = new ValidaAnuidadeProfissionalService(_anuidadeProfissionalRepository.Object, _profissionalSistemaRepository.Object);

            var anuidade = _validaAnuidadeProfissionalService.Validar(ProfissionalID);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Profissional_Dado_Um_Profissional_Com_Exercício_Pago_E_Com_Recuperação_Crédito_De_Dívida_Ativa_Com_Parcela_Retornar_Valido()
        {
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComPessoaID(2)
                .ComAnuidadeDoExercicioQuitada(DateTime.Today.Year, 222, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(DateTime.Today.AddMonths(-2))
                .ComNumeroParcela(1)
                .ComDataPagamento(DateTime.Today)
                .ComValorPago(150)
                .ComRecuperacaoCreditoParcelaID(1)
                .ComValor(150)
                .Criar();

            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder.CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(DateTime.Today.AddMonths(-1))
                .ComNumeroParcela(2)
                .ComRecuperacaoCreditoParcelaID(2)
                .ComValor(150)
                .Criar();

            var recuperacao = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Dívida_Ativa)
                .ComTotalParcelas(2)
                .ComValorDevido(300)
                .AdicionarParcela(recuperacaoParcela)
                .AdicionarParcela(recuperacaoParcela2)
                .Criar();

            profissional.RecuperacoesCredito.Add(recuperacao);

            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>()))
                .Returns(profissional);

            _validaAnuidadeProfissionalService = new ValidaAnuidadeProfissionalService(_anuidadeProfissionalRepository.Object, _profissionalSistemaRepository.Object);

            var anuidade = _validaAnuidadeProfissionalService.Validar(ProfissionalID);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Profissional_Dado_Um_Profissional_Com_Exercício_Pago_Retornar_Valido()
        {
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComPessoaID(2)
                .ComAnuidadeDoExercicioQuitada(DateTime.Today.Year,222,ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>()))
                .Returns(profissional);

            _validaAnuidadeProfissionalService = new ValidaAnuidadeProfissionalService(_anuidadeProfissionalRepository.Object, _profissionalSistemaRepository.Object);

            var anuidade = _validaAnuidadeProfissionalService.Validar(ProfissionalID);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Com_Parcelamento_Em_Dia_Retornar_Valido()
        {
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>()))
                .Returns(_profissionalSistemaFactory.ProfissionalComAnuidadeDoExercicioParceladaEmDia);

            _validaAnuidadeProfissionalService = new ValidaAnuidadeProfissionalService(_anuidadeProfissionalRepository.Object, _profissionalSistemaRepository.Object);

            var anuidade = _validaAnuidadeProfissionalService.Validar(ProfissionalID);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Profissional_Dado_Um_Profissional_Com_Restrição_De_Anuidade_Ativa_Retornar_Valido()
        {
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>()))
               .Returns(_profissionalSistemaFactory.ProfissionalComRestricaoDeAnuidade);

            _validaAnuidadeProfissionalService = new ValidaAnuidadeProfissionalService(_anuidadeProfissionalRepository.Object, _profissionalSistemaRepository.Object);

            var anuidade = _validaAnuidadeProfissionalService.Validar(ProfissionalID);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }
    }

}
