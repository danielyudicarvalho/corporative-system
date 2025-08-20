namespace Test.Logic.Modules.Service.Financeiro.Art
{
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Commons.Util;
    using FluentDateTime;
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
    using static System.DateTime;

    [TestFixture]
    public partial class GerarTituloFinanceiroArtTest
    {
        [Test]
        public void Dado_Gerar_2ª_Via_De_Boleto_Em_Que_O_Tipo_Critério_Cobrança_Do_Titulo_Não_Permita_Gerar_2ª_Via_De_Boleto_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaGerar2ViaBoleto();
            art.TituloFinanceiro.TipoCriterioCobranca.PodeGerarSegundaViaBoleto = false;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarSegundaViaBoleto(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_De_Boleto_Que_Esteja_Com_A_Situação_Diferente_De_Pendente_Ou_Baixado_Manual_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaGerar2ViaBoleto();
            art.TituloFinanceiro.Guias.ToList().ForEach(guia => guia.Boleto.SituacaoValorID = ESituacaoBoleto.CANCELADO);
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarSegundaViaBoleto(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_De_Boleto_Em_Que_Uma_Ou_Mais_Guias_Estejam_Com_Baixa_Automática_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaGerar2ViaBoleto();
            art.TituloFinanceiro.Guias.ToList().ForEach(guia =>
            {
                var movimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComGuia(guia)
                    .ComValor(guia.Valor)
                    .ComDataCredito(Today)
                    .ComDataPagamento(Today)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                    .Criar();
                guia.Movimentos.Add(movimento);
            });
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarSegundaViaBoleto(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Em_Que_A_Data_De_Vencimento_E_Maior_Ou_Igual_Ao_Dia_De_Hoje_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaGerar2ViaBoleto();
            art.TituloFinanceiro.Guias.ToList().ForEach(guia => guia.Boleto.DataVencimento = Today);
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarSegundaViaBoleto(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_De_Boleto_Em_Que_A_ART_Não_Seja_Aposteriore_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaGerar2ViaBoleto();
            art.EhAposteriori = false;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarSegundaViaBoleto(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Realizada_O_Campo_SituacaoValorID_Das_Guias_Originais_Devem_Ser_Substituída()
        {
            var art = ArtObraServicoValidaParaGerar2ViaBoleto();
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarSegundaViaBoleto(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.TituloFinanceiro.GuiasComSituacao(ESituacaoGuia.SUBSTITUIDO).Any());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Realizada_O_Campo_SituacaoValorID_Do_Boleto_Substituído_Deve_Ser_Substituído()
        {
            var art = ArtObraServicoValidaParaGerar2ViaBoleto();
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarSegundaViaBoleto(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.TituloFinanceiro.Guias.Any(guia => guia.Boleto.SituacaoValorID == ESituacaoBoleto.SUBSTITUÍDO));
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Realizada_O_Campo_BoletoSubstituto_Das_Guias_Originais_Devem_Estar_Preenchidos()
        {
            var art = ArtObraServicoValidaParaGerar2ViaBoleto();
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarSegundaViaBoleto(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.TituloFinanceiro.Guias.Any(guia => guia.SituacaoValorID == ESituacaoGuia.SUBSTITUIDO && guia.BoletoSubstituto != null));
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Realizada_O_Titulo_Deve_Possuir_Guias_Ativas_Para_O_Novo_Boleto()
        {
            var art = ArtObraServicoValidaParaGerar2ViaBoleto();
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarSegundaViaBoleto(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.TituloFinanceiro.GuiasComSituacao(ESituacaoGuia.ATIVO).Any());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Realizada_O_Saldo_Do_Título_Deve_Ser_A_Subtração_Do_Valor_Do_Boleto_Antigo_Com_A_Soma_Do_Valor_Do_Novo_Boleto()
        {
            var art = ArtObraServicoValidaParaGerar2ViaBoleto();
            var valorBoletoOriginal = art.TituloFinanceiro.ObterBoletoPorParcela(1).Valor;
            var saldoOriginal = art.TituloFinanceiro.Saldo;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarSegundaViaBoleto(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.TituloFinanceiro.Saldo, saldoOriginal - valorBoletoOriginal + art.TituloFinanceiro.ObterBoletoPorParcela(1).Valor);
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Realizada_O_Vencimento_Do_Boleto_Deve_Ser_O_Último_Dia_Do_Mês_Da_Geração_Da_2ª_Via()
        {
            var art = ArtObraServicoValidaParaGerar2ViaBoleto();
            var dataVencimento = Today.LastDayOfMonth();
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(dataVencimento);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarSegundaViaBoleto(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(dataVencimento, art.TituloFinanceiro.ObterBoletoPorParcela(1).DataVencimento);
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Realizada_O_Vencimento_Da_Nova_Guia_Deve_Ser_O_Vencimento_Da_Guia_Substituída()
        {
            var art = ArtObraServicoValidaParaGerar2ViaBoleto();
            var dataVencimento = art.TituloFinanceiro.Guias.First().DataVencimento;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarSegundaViaBoleto(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(dataVencimento, art.TituloFinanceiro.GuiasComSituacao(ESituacaoGuia.ATIVO).Last().DataVencimento);
        }

        private Art ArtObraServicoValidaParaGerar2ViaBoleto()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            art.EhAposteriori = true;
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(10)
                .ComDataVencimento(Today.AddDays(-1))
                .ComValor(_valorFaixa1ObraServico)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.ART_Equipe)
                .ComDescricao(ETipoCriterioCobranca.ART_Equipe.Descricao())
                .PodendoGerarSegundaViaBoleto()
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComCriterioCobrancaID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(10)
                .ComNumeroDeParcela(1)
                .ComCriterioCobrancaID(157)
                .ComValor(boleto.Valor)
                .ComBoleto(boleto)
                .ComDataVencimento(boleto.DataVencimento)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .Criar();
            boleto.Guias.Add(guia);
            art.TituloFinanceiro = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(guia.Valor)
                .ComSaldo(_valorFaixa1ObraServico)
                .ComDataVencimento(boleto.DataVencimento)
                .AdicionarGuia(guia)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .AdicionarArt(art)
                .Criar();
            guia.Titulo = art.TituloFinanceiro;
            art.TituloFinanceiroID = art.TituloFinanceiro.TituloID;
            return art;
        }
    }
}