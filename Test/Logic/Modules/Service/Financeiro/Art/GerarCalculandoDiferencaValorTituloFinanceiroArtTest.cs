namespace Test.Logic.Modules.Service.Financeiro.Art
{
    using Builders.Art;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Art;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Financeiro;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    [TestFixture]
    public partial class GerarTituloFinanceiroArtTest
    {
        [Test]
        public void Dado_Gerar_Título_Financeiro_Calculando_Diferenca_Do_Valor_Em_Que_A_Maior_Faixa_De_Pagamento_Seja_Maior_Ou_Igual_A_Faixa_De_Pagamento_Atual_O_Título_Financeiro_Não_Deve_Estar_Preenchido()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            art.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComFaixaPagamento(0)
                .Criar();
            art.ArtSubstituidaID = art.ArtSubstituida.ArtID;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());
            _artService.Setup(_ => _.ConfigurarFaixaPagamentoArt(It.IsAny<Art>(), It.IsAny<int>(), It.IsAny<decimal>())).Returns(ArtValidaParaConfirmarEmissaoComFaixaPagamentoConfigurada(art, 100, 0));

            art = _service.GerarTituloCalculandoDiferencaValor(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(null, art.TituloFinanceiro);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Calculando_Diferenca_Do_Valor_Em_Que_A_Maior_Faixa_De_Pagamento_Seja_Maior_Ou_Igual_A_Faixa_De_Pagamento_Atual_A_Faixa_De_Pagamento_Não_Deve_Estar_Preenchida()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            art.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComFaixaPagamento(0)
                .Criar();
            art.ArtSubstituidaID = art.ArtSubstituida.ArtID;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());
            _artService.Setup(_ => _.ConfigurarFaixaPagamentoArt(It.IsAny<Art>(), It.IsAny<int>(), It.IsAny<decimal>())).Returns(ArtValidaParaConfirmarEmissaoComFaixaPagamentoConfigurada(art, 100, 0));

            art = _service.GerarTituloCalculandoDiferencaValor(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(null, art.FaixaPagamento);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Calculando_Diferenca_Do_Valor_Em_Que_O_Valor_Do_Título_Financeiro_Gerado_Seja_Menor_Que_O_Valor_Da_ART_Anterior_O_Título_Financeiro_Não_Deve_Estar_Preenchido()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .ComValor(500)
                .Criar();
            var guia = GuiaBuilder.CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(boleto.Valor)
                .ComNumeroDeParcela(1)
                .ComBoleto(boleto)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComValor(boleto.Valor)
                .ComSaldo(0)
                .ComTotalDeParcelas(1)
                .ComPagamento(boleto.Valor)
                .AdicionarGuia(guia)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            art.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComFaixaPagamento(1)
                .ComTituloFinanceiro(titulo)
                .Criar();
            art.ArtSubstituidaID = art.ArtSubstituida.ArtID;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());
            _artService.Setup(_ => _.ConfigurarFaixaPagamentoArt(It.IsAny<Art>(), It.IsAny<int>(), It.IsAny<decimal>())).Returns(ArtValidaParaConfirmarEmissaoComFaixaPagamentoConfigurada(art, art.ArtSubstituida.TituloFinanceiro.Valor - 10, (art.ArtSubstituida.FaixaPagamento ?? 1) + 1));

            art = _service.GerarTituloCalculandoDiferencaValor(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(null, art.TituloFinanceiro);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Calculando_Diferenca_Do_Valor_Em_Que_O_Valor_Do_Título_Financeiro_Gerado_Seja_Menor_Que_O_Valor_Da_ART_Anterior_A_Faixa_De_Pagamento_Não_Deve_Estar_Preenchida()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .ComValor(500)
                .Criar();
            var guia = GuiaBuilder.CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(boleto.Valor)
                .ComNumeroDeParcela(1)
                .ComBoleto(boleto)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComValor(boleto.Valor)
                .ComSaldo(0)
                .ComTotalDeParcelas(1)
                .ComPagamento(boleto.Valor)
                .AdicionarGuia(guia)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            art.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComFaixaPagamento(1)
                .ComTituloFinanceiro(titulo)
                .Criar();
            art.ArtSubstituidaID = art.ArtSubstituida.ArtID;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());
            _artService.Setup(_ => _.ConfigurarFaixaPagamentoArt(It.IsAny<Art>(), It.IsAny<int>(), It.IsAny<decimal>())).Returns(ArtValidaParaConfirmarEmissaoComFaixaPagamentoConfigurada(art, art.ArtSubstituida.TituloFinanceiro.Valor - 10, (art.ArtSubstituida.FaixaPagamento ?? 1) + 1));

            art = _service.GerarTituloCalculandoDiferencaValor(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(null, art.FaixaPagamento);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Calculando_Diferenca_Do_Valor_Em_Que_O_Valor_Do_Título_Financeiro_Gerado_Seja_Maior_Que_O_Valor_Da_ART_Anterior_O_Valor_Do_Título_Financeiro_Deve_Ser_A_Diferença_Do_Valor_Do_Novo_Título_Com_O_Valor_Da_Art_Substituída()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .ComValor(10)
                .Criar();
            var guia = GuiaBuilder.CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(boleto.Valor)
                .ComNumeroDeParcela(1)
                .ComBoleto(boleto)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComValor(boleto.Valor)
                .ComSaldo(0)
                .ComTotalDeParcelas(1)
                .ComPagamento(boleto.Valor)
                .AdicionarGuia(guia)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            art.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComFaixaPagamento(1)
                .ComTituloFinanceiro(titulo)
                .Criar();
            art.ArtSubstituidaID = art.ArtSubstituida.ArtID;
            var criterioCobranca = CriterioCobrancaObraServico();
            var criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia = CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico);
            var diferencaValor = criterioCobranca.ObterFaixaPeloIntervalo(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia.Valor ?? 0).Valor - art.ArtSubstituida.TituloFinanceiro.Valor;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());
            _artService.Setup(_ => _.ConfigurarFaixaPagamentoArt(It.IsAny<Art>(), It.IsAny<int>(), It.IsAny<decimal>())).Returns(ArtValidaParaConfirmarEmissaoComFaixaPagamentoConfigurada(art, art.ArtSubstituida.TituloFinanceiro.Valor + 100, (art.ArtSubstituida.FaixaPagamento ?? 1) + 1));

            art = _service.GerarTituloCalculandoDiferencaValor(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(diferencaValor, art.TituloFinanceiro.Valor);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Calculando_Diferenca_Do_Valor_Em_Que_O_Valor_Do_Título_Financeiro_Gerado_Seja_Maior_Que_O_Valor_Da_ART_Anterior_O_Saldo_Do_Título_Financeiro_Deve_Ser_A_Diferença_Do_Valor_Do_Novo_Título_Com_O_Valor_Da_Art_Substituída()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .ComValor(10)
                .Criar();
            var guia = GuiaBuilder.CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(boleto.Valor)
                .ComNumeroDeParcela(1)
                .ComBoleto(boleto)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComValor(boleto.Valor)
                .ComSaldo(0)
                .ComTotalDeParcelas(1)
                .ComPagamento(boleto.Valor)
                .AdicionarGuia(guia)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            art.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComFaixaPagamento(1)
                .ComTituloFinanceiro(titulo)
                .Criar();
            art.ArtSubstituidaID = art.ArtSubstituida.ArtID;
            var criterioCobranca = CriterioCobrancaObraServico();
            var criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia = CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico);
            var diferencaValor = criterioCobranca.ObterFaixaPeloIntervalo(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia.Valor ?? 0).Valor - art.ArtSubstituida.TituloFinanceiro.Valor;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());
            _artService.Setup(_ => _.ConfigurarFaixaPagamentoArt(It.IsAny<Art>(), It.IsAny<int>(), It.IsAny<decimal>())).Returns(ArtValidaParaConfirmarEmissaoComFaixaPagamentoConfigurada(art, art.ArtSubstituida.TituloFinanceiro.Valor + 100, (art.ArtSubstituida.FaixaPagamento ?? 1) + 1));

            art = _service.GerarTituloCalculandoDiferencaValor(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(diferencaValor, art.TituloFinanceiro.Saldo);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Calculando_Diferenca_Do_Valor_Em_Que_O_Valor_Do_Título_Financeiro_Gerado_Seja_Maior_Que_O_Valor_Da_ART_Anterior_O_Valor_Da_Guia_Do_Título_Financeiro_Deve_Ser_A_Diferença_Do_Valor_Do_Novo_Título_Com_O_Valor_Da_Art_Substituída()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .ComValor(10)
                .Criar();
            var guia = GuiaBuilder.CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(boleto.Valor)
                .ComNumeroDeParcela(1)
                .ComBoleto(boleto)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComValor(boleto.Valor)
                .ComSaldo(0)
                .ComTotalDeParcelas(1)
                .ComPagamento(boleto.Valor)
                .AdicionarGuia(guia)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            art.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComFaixaPagamento(1)
                .ComTituloFinanceiro(titulo)
                .Criar();
            art.ArtSubstituidaID = art.ArtSubstituida.ArtID;
            var criterioCobranca = CriterioCobrancaObraServico();
            var criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia = CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico);
            var diferencaValor = criterioCobranca.ObterFaixaPeloIntervalo(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia.Valor ?? 0).Valor - art.ArtSubstituida.TituloFinanceiro.Valor;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());
            _artService.Setup(_ => _.ConfigurarFaixaPagamentoArt(It.IsAny<Art>(), It.IsAny<int>(), It.IsAny<decimal>())).Returns(ArtValidaParaConfirmarEmissaoComFaixaPagamentoConfigurada(art, art.ArtSubstituida.TituloFinanceiro.Valor + 100, (art.ArtSubstituida.FaixaPagamento ?? 1) + 1));

            art = _service.GerarTituloCalculandoDiferencaValor(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(diferencaValor, art.TituloFinanceiro.Guias.First().Valor);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Calculando_Diferenca_Do_Valor_Em_Que_O_Valor_Do_Título_Financeiro_Gerado_Seja_Maior_Que_O_Valor_Da_ART_Anterior_O_Valor_Do_Boleto_Da_Guia_Do_Título_Financeiro_Deve_Ser_A_Diferença_Do_Valor_Do_Novo_Título_Com_O_Valor_Da_Art_Substituída()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .ComValor(10)
                .Criar();
            var guia = GuiaBuilder.CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(boleto.Valor)
                .ComNumeroDeParcela(1)
                .ComBoleto(boleto)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComValor(boleto.Valor)
                .ComSaldo(0)
                .ComTotalDeParcelas(1)
                .ComPagamento(boleto.Valor)
                .AdicionarGuia(guia)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            art.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComFaixaPagamento(1)
                .ComTituloFinanceiro(titulo)
                .Criar();
            art.ArtSubstituidaID = art.ArtSubstituida.ArtID;
            var criterioCobranca = CriterioCobrancaObraServico();
            var criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia = CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico);
            var diferencaValor = criterioCobranca.ObterFaixaPeloIntervalo(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia.Valor ?? 0).Valor - art.ArtSubstituida.TituloFinanceiro.Valor;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());
            _artService.Setup(_ => _.ConfigurarFaixaPagamentoArt(It.IsAny<Art>(), It.IsAny<int>(), It.IsAny<decimal>())).Returns(ArtValidaParaConfirmarEmissaoComFaixaPagamentoConfigurada(art, art.ArtSubstituida.TituloFinanceiro.Valor + 100, (art.ArtSubstituida.FaixaPagamento ?? 1) + 1));

            art = _service.GerarTituloCalculandoDiferencaValor(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(diferencaValor, art.TituloFinanceiro.Guias.First().Boleto.Valor);
        }

        private Art ArtValidaParaConfirmarEmissaoComFaixaPagamentoConfigurada(Art art, decimal valor, int faixa)
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .ComValor(valor)
                .Criar();
            var guia = GuiaBuilder.CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(valor)
                .ComNumeroDeParcela(1)
                .ComBoleto(boleto)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComValor(150)
                .ComTotalDeParcelas(1)
                .ComPagamento(150)
                .AdicionarGuia(guia)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            art.TituloFinanceiro = titulo;
            art.FaixaPagamento = faixa;
            return art;
        }
    }
}