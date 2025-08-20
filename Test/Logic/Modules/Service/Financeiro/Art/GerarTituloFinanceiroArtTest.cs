namespace Test.Logic.Modules.Service.Financeiro.Art
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Art;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Services.Financeiro;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GerarTituloFinanceiroArtTest : BaseServiceTest
    {
        private readonly ITituloFinanceiroArtService _service;
        private readonly Mock<ICriterioCobrancaRepository> _criterioCobrancaRepository;
        private readonly Mock<IFeriadoRepository> _feriadoRepository;
        private readonly Mock<IPessoaRepository> _pessoaRepository;
        private readonly Mock<IBoletoService> _boletoService;
        private readonly Mock<IArtService> _artService;
        private DateTime _dataVencimentoArt => Today.AddDays(15);

        public GerarTituloFinanceiroArtTest()
        {
            var repository = new Mock<ITituloFinanceiroRepository>();
            _criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>();
            _feriadoRepository = new Mock<IFeriadoRepository>();
            _pessoaRepository = new Mock<IPessoaRepository>();
            _boletoService = new Mock<IBoletoService>();
            _artService = new Mock<IArtService>();

            repository.Setup(_ => _.Atualizar(It.IsAny<Titulo>())).Returns(true);

            _service = new TituloFinanceiroArtService(repository.Object, _criterioCobrancaRepository.Object, _feriadoRepository.Object, _pessoaRepository.Object, _boletoService.Object, _artService.Object);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_Não_Seja_Possível_Obter_O_Tipo_Do_Critério_De_Cobrança_Na_ART_Deve_Retornar_Quebra_Regra()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            art.TipoArtValorID = 0;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_Não_Seja_Possível_Obter_O_Critério_De_Cobrança_Deve_Retornar_Quebra_Regra()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns((CriterioCobranca)null).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_Não_Seja_Possível_Obter_O_Critério_De_Cobrança_Para_Utilizar_No_Convênio_Deve_Retornar_Quebra_Regra()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns((CriterioCobranca)null);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_Não_Seja_Possível_Obter_O_Critério_De_Cobrança_ART_Taxa_Miníma_Atual_Deve_Retornar_Quebra_Regra()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns((CriterioCobranca)null);

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_O_Pagador_Da_ART_Não_Possua_Endereço_De_Correspondência_Deve_Retornar_Quebra_Regra()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            art.Profissional.Enderecos.Clear();
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Realizado_Em_Que_O_Profissional_Possua_Restrição_De_Mandado_De_Segurança_Que_Impede_Cobrança_De_ART_O_Saldo_Do_Título_Financeiro_Deve_Ser_Zero()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            var restricao = RestricaoBuilder
                .CriarUmaNovaRestricao()
                .ComTipoRestricao(ETipoRestricao.Decisão_Judicial________Impede_cobrança_ART)
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .Criar();
            art.Profissional.Restricoes.Add(restricao);
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(0, art.TituloFinanceiro.Saldo);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Realizado_Em_Que_O_Profissional_Possua_Restrição_De_Mandado_De_Segurança_Que_Impede_Cobrança_De_ART_O_Total_De_Parcelas_Do_Título_Financeiro_Deve_Ser_Zero()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            var restricao = RestricaoBuilder
                .CriarUmaNovaRestricao()
                .ComTipoRestricao(ETipoRestricao.Decisão_Judicial________Impede_cobrança_ART)
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .Criar();
            art.Profissional.Restricoes.Add(restricao);
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(0, art.TituloFinanceiro.TotalParcelas);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Realizado_Em_Que_O_Profissional_Possua_Restrição_Por_Título_De_Mandado_De_Segurança_Que_Impede_Cobrança_De_ART_O_Saldo_Do_Título_Financeiro_Deve_Ser_Zero()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            var restricao = RestricaoBuilder
                .CriarUmaNovaRestricao()
                .ComTipoRestricao(ETipoRestricao.Decisão_Judicial________Impede_cobrança_ART)
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .Criar();
            art.Profissional.Titulos.First().TituloProfissional.Restricoes.Add(restricao);
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(0, art.TituloFinanceiro.Saldo);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Realizado_Em_Que_O_Profissional_Possua_Restrição_Por_Título_De_Mandado_De_Segurança_Que_Impede_Cobrança_De_ART_O_Total_De_Parcelas_Do_Título_Financeiro_Deve_Ser_Zero()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            var restricao = RestricaoBuilder
                .CriarUmaNovaRestricao()
                .ComTipoRestricao(ETipoRestricao.Decisão_Judicial________Impede_cobrança_ART)
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .Criar();
            art.Profissional.Titulos.First().TituloProfissional.Restricoes.Add(restricao);
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(0, art.TituloFinanceiro.TotalParcelas);
        }

        private ProfissionalSistema ProfissionalSistemaValido()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("65035520846")
                .ComPessoaID(5)
                .ComNome("Interessado")
                .ComEnderecoDeCorrespondecia()
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
            return ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComTituloSuperiorDefinitivoValido()
                .AdicionarPessoaFisica(pessoaFisica)
                .Criar();
        }
        private CriterioCobranca CriterioCobrancaArtTaxaMinimaAtual()
        {
            return CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(10)
                .ComAnoReferencia(Today.Year)
                .ComValor(10)
                .Criar();
        }
        private CriterioCobranca CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(decimal valor)
        {
            return CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(10)
                .ComValor(valor)
                .Criar();
        }
        private Boleto Boleto()
        {
            return BoletoBuilder
                .CriarUmNovoBoleto()
                .ComValor(_valorFaixa3ObraServico)
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia()
                .ComGuiaID(11)
                .ComNumeroDeParcela(1)
                .ComCriterioCobrancaID(157)
                .ComValor(_valorFaixa3ObraServico)
                .ComDataVencimento(Today.AddDays(10))
                .ComSituacao(ESituacaoGuia.ATIVO)
                .Criar())
                .Criar();
        }
    }
}