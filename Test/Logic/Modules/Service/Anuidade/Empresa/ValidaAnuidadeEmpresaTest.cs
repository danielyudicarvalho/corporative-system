namespace Test.Logic.Modules.Service.Anuidade.Empresa
{
    using Builders.Cadastro.PessoaJuridica;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.RecuperacaoCredito;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Anuidade;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade.Empresa;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade.Profissional;
    using global::Domain.Logic.Services.Anuidade.Empresa;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public class ValidaAnuidadeEmpresaTest : AnuidadeTestBase
    {
        private IValidaAnuidadeEmpresaService _validaAnuidadeEmpresaService;
        private readonly Mock<IValidaAnuidadeProfissionalService> _validaAnuidadeProfissionalService;
        private const int empresaID = 22;

        public ValidaAnuidadeEmpresaTest()
        {
            _validaAnuidadeProfissionalService = new Mock<IValidaAnuidadeProfissionalService>();
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Que_Não_Possui_Anuidade_Gerada_Retornar_Anuidade_Não_Gerada()
        {
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa4));
            _validaAnuidadeEmpresaService = new ValidaAnuidadeEmpresaService(RepositorioAnuidadeEmpresa.Object, RepositorioEmpresaSistema.Object, _validaAnuidadeProfissionalService.Object);

            var anuidade = _validaAnuidadeEmpresaService.Validar(empresaID);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_A_Primeira_Anuidade_Em_Aberto_Retornar_Primeira_Anuidade_Aberta()
        {
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EmpresaSistemaFactory.EmpresaComPrimeiraAnuidadeEmAberto);
            _validaAnuidadeEmpresaService = new ValidaAnuidadeEmpresaService(RepositorioAnuidadeEmpresa.Object, RepositorioEmpresaSistema.Object, _validaAnuidadeProfissionalService.Object);

            var anuidade = _validaAnuidadeEmpresaService.Validar(empresaID);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_Anuidades_Em_Aberto_Retornar_Os_Exercicios_Abertos()
        {
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EmpresaSistemaFactory.EmpresaComMaisTresAnuidadeEmAberto);
            _validaAnuidadeEmpresaService = new ValidaAnuidadeEmpresaService(RepositorioAnuidadeEmpresa.Object, RepositorioEmpresaSistema.Object, _validaAnuidadeProfissionalService.Object);

            var anuidade = _validaAnuidadeEmpresaService.Validar(empresaID);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_Parcelamento_Em_Aberto_Retornar_Exercício_Do_Parcelamento_Aberto()
        {
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EmpresaSistemaFactory.EmpresaComParcelamentoIniciadoEComParcelasEmAberto);
            _validaAnuidadeEmpresaService = new ValidaAnuidadeEmpresaService(RepositorioAnuidadeEmpresa.Object, RepositorioEmpresaSistema.Object, _validaAnuidadeProfissionalService.Object);

            var anuidade = _validaAnuidadeEmpresaService.Validar(empresaID);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_Exercício_Em_Aberto_Retornar_Exercício_Aberto()
        {
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EmpresaSistemaFactory.GeraEmpresaComCapitalSocialEAnuidadeDoExercicioAnteriorEmAberto(CapitalSocialFaixa1, ExercicioCorrente));
            _validaAnuidadeEmpresaService = new ValidaAnuidadeEmpresaService(RepositorioAnuidadeEmpresa.Object, RepositorioEmpresaSistema.Object, _validaAnuidadeProfissionalService.Object);

            var anuidade = _validaAnuidadeEmpresaService.Validar(empresaID);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_Exercício_Pago_Retornar_Valida()
        {
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EmpresaSistemaFactory.EmpresaComAnuidadeDoExercicioPaga);
            _validaAnuidadeEmpresaService = new ValidaAnuidadeEmpresaService(RepositorioAnuidadeEmpresa.Object, RepositorioEmpresaSistema.Object, _validaAnuidadeProfissionalService.Object);

            var anuidade = _validaAnuidadeEmpresaService.Validar(empresaID);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_Parcelamento_Em_Dia_Retornar_Valida()
        {
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EmpresaSistemaFactory.EmpresaComParcelamentoEmDia);
            _validaAnuidadeEmpresaService = new ValidaAnuidadeEmpresaService(RepositorioAnuidadeEmpresa.Object, RepositorioEmpresaSistema.Object, _validaAnuidadeProfissionalService.Object);

            var anuidade = _validaAnuidadeEmpresaService.Validar(empresaID);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_Renegociacao_E_Nenhuma_Parcela_Paga_Retornar_Debito()
        {
            var empresa = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComEnderecoDeCorrespondencia()
                .ComAnuidadeRenegociacaoEmAberto(ExercicioCorrente,500)
                .ComAnuidadeRenegociacaoEmAberto(ExercicioCorrente -1, 500)
                .Criar();
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(empresa);
            _validaAnuidadeEmpresaService = new ValidaAnuidadeEmpresaService(RepositorioAnuidadeEmpresa.Object, RepositorioEmpresaSistema.Object, _validaAnuidadeProfissionalService.Object);

            var anuidade = _validaAnuidadeEmpresaService.Validar(empresaID);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_Restrição_De_Anuidade_Ativa_Retornar_Valida()
        {
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EmpresaSistemaFactory.EmpresaComRestricaoDeAnuidade);
            _validaAnuidadeEmpresaService = new ValidaAnuidadeEmpresaService(RepositorioAnuidadeEmpresa.Object, RepositorioEmpresaSistema.Object, _validaAnuidadeProfissionalService.Object);

            var anuidade = _validaAnuidadeEmpresaService.Validar(empresaID);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_Exercício_Pago_E_O_Quadro_Tecnico_Com_Anuidade_Atrasada_Retornar_Anuidade_Atrasada()
        {
            var empresa = EmpresaSistemaFactory.EmpresaComAnuidadeDoExercicioPaga;
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComProfissionalPessoaID(22)
                .ComEmpresaSistema(empresa)
                .ComEmpresaPessoaID(empresaID)
                .ComDataInicio(Today.AddMonths(-5))
                .ComNumeroART("1300020170025")
                .ComArtID(15)
                .ComUsuarioCadastroID(2)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            empresa.ProfissionaisQuadroTecnico.Add(quadroTecnico);
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(empresa);
            var anuidadeProfissional = new AnuidadeProfissional { EhValido = false };
            anuidadeProfissional.AdicionarMensagem("Profissional com Débito de Anuidade", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            _validaAnuidadeProfissionalService.Setup(x => x.Validar(It.IsAny<int>())).Returns(anuidadeProfissional);
            _validaAnuidadeEmpresaService = new ValidaAnuidadeEmpresaService(RepositorioAnuidadeEmpresa.Object, RepositorioEmpresaSistema.Object, _validaAnuidadeProfissionalService.Object);

            var anuidade = _validaAnuidadeEmpresaService.ValidarComQuadroTecnico(empresaID);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_Exercício_Pago_E_O_Quadro_Tecnico_Com_Anuidade_Paga_Retornar_Valida()
        {
            var empresa = EmpresaSistemaFactory.EmpresaComAnuidadeDoExercicioPaga;
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComProfissionalPessoaID(22)
                .ComEmpresaSistema(empresa)
                .ComEmpresaPessoaID(empresaID)
                .ComDataInicio(Today.AddMonths(-5))
                .ComNumeroART("1300020170025")
                .ComArtID(15)
                .ComUsuarioCadastroID(2)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            empresa.ProfissionaisQuadroTecnico.Add(quadroTecnico);
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(empresa);
            _validaAnuidadeProfissionalService.Setup(x => x.Validar(It.IsAny<int>())).Returns(new AnuidadeProfissional { EhValido = true });
            _validaAnuidadeEmpresaService = new ValidaAnuidadeEmpresaService(RepositorioAnuidadeEmpresa.Object, RepositorioEmpresaSistema.Object, _validaAnuidadeProfissionalService.Object);

            var anuidade = _validaAnuidadeEmpresaService.ValidarComQuadroTecnico(empresaID);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_Exercício_Pago_E_Com_Recuperação_Crédito_De_Anuidade_Ativa_Sem_Pagamento_De_Nenhuma_Parcela_Retornar_Quebra_De_Regra()
        {
            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddDays(15))
                .ComNumeroParcela(1)
                .ComRecuperacaoCreditoParcelaID(1)
                .ComValor(150)
                .Criar();
            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddDays(15))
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
            var empresa = EmpresaSistemaFactory.EmpresaComAnuidadeDoExercicioPaga;
            empresa.RecuperacoesCredito.Add(recuperacao);
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComProfissionalPessoaID(22)
                .ComEmpresaSistema(empresa)
                .ComEmpresaPessoaID(empresaID)
                .ComDataInicio(Today.AddMonths(-5))
                .ComNumeroART("1300020170025")
                .ComArtID(15)
                .ComUsuarioCadastroID(2)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            empresa.ProfissionaisQuadroTecnico.Add(quadroTecnico);
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(empresa);
            _validaAnuidadeProfissionalService.Setup(x => x.Validar(It.IsAny<int>())).Returns(new AnuidadeProfissional { EhValido = true });
            _validaAnuidadeEmpresaService = new ValidaAnuidadeEmpresaService(RepositorioAnuidadeEmpresa.Object, RepositorioEmpresaSistema.Object, _validaAnuidadeProfissionalService.Object);

            var anuidade = _validaAnuidadeEmpresaService.ValidarComQuadroTecnico(empresaID);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_Exercício_Pago_E_Com_Recuperação_Crédito_De_Anuidade_Ativa_Com_Parcela_Em_Atraso_Retornar_Quebra_De_Regra()
        {
            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(-2))
                .ComNumeroParcela(1)
                .ComDataPagamento(Today)
                .ComValorPago(150)
                .ComRecuperacaoCreditoParcelaID(1)
                .ComValor(150)
                .Criar();
            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(-1))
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
            var empresa = EmpresaSistemaFactory.EmpresaComAnuidadeDoExercicioPaga;
            empresa.RecuperacoesCredito.Add(recuperacao);
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComProfissionalPessoaID(22)
                .ComEmpresaSistema(empresa)
                .ComEmpresaPessoaID(empresaID)
                .ComDataInicio(Today.AddMonths(-5))
                .ComNumeroART("1300020170025")
                .ComArtID(15)
                .ComUsuarioCadastroID(2)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            empresa.ProfissionaisQuadroTecnico.Add(quadroTecnico);
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(empresa);
            _validaAnuidadeProfissionalService.Setup(x => x.Validar(It.IsAny<int>())).Returns(new AnuidadeProfissional { EhValido = true });
            _validaAnuidadeEmpresaService = new ValidaAnuidadeEmpresaService(RepositorioAnuidadeEmpresa.Object, RepositorioEmpresaSistema.Object, _validaAnuidadeProfissionalService.Object);

            var anuidade = _validaAnuidadeEmpresaService.ValidarComQuadroTecnico(empresaID);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_Exercício_Pago_E_Com_Recuperação_Crédito_De_Anuidade_Ativa_Com_Parcela_Em_Dia_Retornar_Valido()
        {
            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(-2))
                .ComNumeroParcela(1)
                .ComDataPagamento(Today)
                .ComValorPago(150)
                .ComRecuperacaoCreditoParcelaID(1)
                .ComValor(150)
                .Criar();
            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(1))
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
            var empresa = EmpresaSistemaFactory.EmpresaComAnuidadeDoExercicioPaga;
            empresa.RecuperacoesCredito.Add(recuperacao);
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComProfissionalPessoaID(22)
                .ComEmpresaSistema(empresa)
                .ComEmpresaPessoaID(empresaID)
                .ComDataInicio(Today.AddMonths(-5))
                .ComNumeroART("1300020170025")
                .ComArtID(15)
                .ComUsuarioCadastroID(2)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            empresa.ProfissionaisQuadroTecnico.Add(quadroTecnico);
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(empresa);
            _validaAnuidadeProfissionalService.Setup(x => x.Validar(It.IsAny<int>())).Returns(new AnuidadeProfissional { EhValido = true });
            _validaAnuidadeEmpresaService = new ValidaAnuidadeEmpresaService(RepositorioAnuidadeEmpresa.Object, RepositorioEmpresaSistema.Object, _validaAnuidadeProfissionalService.Object);

            var anuidade = _validaAnuidadeEmpresaService.ValidarComQuadroTecnico(empresaID);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_Exercício_Pago_E_Com_Recuperação_Crédito_De_Anuidade_Quite_Retornar_Valido()
        {
            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(-2))
                .ComNumeroParcela(1)
                .ComDataPagamento(Today)
                .ComValorPago(150)
                .ComRecuperacaoCreditoParcelaID(1)
                .ComValor(150)
                .Criar();
            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(-1))
                .ComNumeroParcela(2)
                .ComDataPagamento(Today)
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
            var empresa = EmpresaSistemaFactory.EmpresaComAnuidadeDoExercicioPaga;
            empresa.RecuperacoesCredito.Add(recuperacao);
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComProfissionalPessoaID(22)
                .ComEmpresaSistema(empresa)
                .ComEmpresaPessoaID(empresaID)
                .ComDataInicio(Today.AddMonths(-5))
                .ComNumeroART("1300020170025")
                .ComArtID(15)
                .ComUsuarioCadastroID(2)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            empresa.ProfissionaisQuadroTecnico.Add(quadroTecnico);
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(empresa);
            _validaAnuidadeProfissionalService.Setup(x => x.Validar(It.IsAny<int>())).Returns(new AnuidadeProfissional { EhValido = true });
            _validaAnuidadeEmpresaService = new ValidaAnuidadeEmpresaService(RepositorioAnuidadeEmpresa.Object, RepositorioEmpresaSistema.Object, _validaAnuidadeProfissionalService.Object);

            var anuidade = _validaAnuidadeEmpresaService.ValidarComQuadroTecnico(empresaID);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Com_Exercício_Pago_E_Com_Recuperação_Crédito_De_Dívida_Ativa_Com_Parcela_Retornar_Valido()
        {
            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(-2))
                .ComNumeroParcela(1)
                .ComDataPagamento(Today)
                .ComValorPago(150)
                .ComRecuperacaoCreditoParcelaID(1)
                .ComValor(150)
                .Criar();
            var recuperacaoParcela2 = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(-1))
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
            var empresa = EmpresaSistemaFactory.EmpresaComAnuidadeDoExercicioPaga;
            empresa.RecuperacoesCredito.Add(recuperacao);
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComProfissionalPessoaID(22)
                .ComEmpresaSistema(empresa)
                .ComEmpresaPessoaID(empresaID)
                .ComDataInicio(Today.AddMonths(-5))
                .ComNumeroART("1300020170025")
                .ComArtID(15)
                .ComUsuarioCadastroID(2)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            empresa.ProfissionaisQuadroTecnico.Add(quadroTecnico);
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(empresa);
            _validaAnuidadeProfissionalService.Setup(x => x.Validar(It.IsAny<int>())).Returns(new AnuidadeProfissional { EhValido = true });
            _validaAnuidadeEmpresaService = new ValidaAnuidadeEmpresaService(RepositorioAnuidadeEmpresa.Object, RepositorioEmpresaSistema.Object, _validaAnuidadeProfissionalService.Object);

            var anuidade = _validaAnuidadeEmpresaService.ValidarComQuadroTecnico(empresaID);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Tipo_Consorcio_Com_Componente_Com_Anuidade_Atrasada_Retornar_Anuidade_Atrasada()
        {
            var empresa = EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa4);
            empresa.TipoEmpresaValorID = ETipoEmpresa.Consórcio;
            var componenteEmpresa = ComponenteEmpresaBuilder
                .CriarUmNovoComponenteEmpresa()
                .ComCpfCnpj("85863876000114")
                .ComSituacao(ESituacaoComponenteEmpresa.ATIVO)
                .ComPessoaJuridica(empresa)
                .Criar();
            empresa.Componentes.Add(componenteEmpresa);
            var empresaComponenste = EmpresaSistemaFactory.EmpresaComMaisTresAnuidadeEmAberto;
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(empresa);
            RepositorioEmpresaSistema.Setup(x => x.ObterAtivaPorCnpj(It.IsAny<string>())).Returns(empresaComponenste);

            var anuidade = _validaAnuidadeEmpresaService.Validar(empresaID);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Tipo_Consorcio_Com_Componente_Com_Anuidade_Em_Dia_Retornar_Anuidade_Valida()
        {
            var empresa = EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa4);
            empresa.TipoEmpresaValorID = ETipoEmpresa.Consórcio;
            var componenteEmpresa = ComponenteEmpresaBuilder
                .CriarUmNovoComponenteEmpresa()
                .ComCpfCnpj("85863876000114")
                .ComSituacao(ESituacaoComponenteEmpresa.ATIVO)
                .ComPessoaJuridica(empresa)
                .Criar();
            empresa.Componentes.Add(componenteEmpresa);
            var empresaComponenste = EmpresaSistemaFactory.EmpresaComAnuidadeDoExercicioPaga;
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(empresa);
            RepositorioEmpresaSistema.Setup(x => x.ObterAtivaPorCnpj(It.IsAny<string>())).Returns(empresaComponenste);

            var anuidade = _validaAnuidadeEmpresaService.Validar(empresaID);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }
    }
}