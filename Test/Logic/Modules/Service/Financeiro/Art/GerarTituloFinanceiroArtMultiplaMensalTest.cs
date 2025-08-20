namespace Test.Logic.Modules.Service.Financeiro.Art
{
    using Builders.Art;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Cadastro;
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
        private readonly decimal _valorFaixa1MultiplaMensal = new decimal(1.61);
        private readonly decimal _valorFaixa2MultiplaMensal = new decimal(3.27);
        private readonly decimal _valorFaixa3MultiplaMensal = new decimal(4.87);
        private readonly decimal _valorFaixa4MultiplaMensal = new decimal(8.16);
        private readonly decimal _valorFaixa5MultiplaMensal = new decimal(13.12);
        private readonly decimal _valorFaixa6MultiplaMensal = new decimal(19.67);
        private readonly decimal _valorFaixa7MultiplaMensal = new decimal(26.39);
        private readonly decimal _valorFaixa8MultiplaMensal = new decimal(82.94);
        private readonly decimal _valorFaixa9MultiplaMensal = new decimal(145.15);
        private readonly decimal _valorFaixa10MultiplaMensal = new decimal(218.54);

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_A_ART_Seja_De_Multipla_Mensal_E_O_Critério_De_Cobrança_Não_Possua_O_Campo_TabelaFaixaReferencia_Preenchido_Deve_Retornar_Quebra_Regra()
        {
            var art = ArtMultiplaMensalValidaParaGerarTituloFinanceiro();
            var criterioCobranca = CriterioCobrancaMultiplaMensal();
            criterioCobranca.TabelaFaixaReferencia = null;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaMultiplaMensal());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1MultiplaMensal));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_A_ART_Seja_De_Multipla_Mensal_E_O_Critério_De_Cobrança_Não_Possua_O_Campo_CampoRetornoFaixaReferencia_Preenchido_Deve_Retornar_Quebra_Regra()
        {
            var art = ArtMultiplaMensalValidaParaGerarTituloFinanceiro();
            var criterioCobranca = CriterioCobrancaMultiplaMensal();
            criterioCobranca.CampoRetornoFaixaReferencia = null;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaMultiplaMensal());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1MultiplaMensal));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_A_ART_Seja_De_Multipla_Mensal_E_O_Critério_De_Cobrança_Não_Possua_O_Campo_CampoPrimaryKeyFaixaReferencia_Preenchido_Deve_Retornar_Quebra_Regra()
        {
            var art = ArtMultiplaMensalValidaParaGerarTituloFinanceiro();
            var criterioCobranca = CriterioCobrancaMultiplaMensal();
            criterioCobranca.CampoPrimaryKeyFaixaReferencia = null;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaMultiplaMensal());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1MultiplaMensal));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_A_ART_Seja_De_Multipla_Mensal_E_Não_Seja_Possível_Obter_O_Critério_De_Cobrança_Valor_Decimal_Para_Cálculo_Que_Utiliza_Faixa_Referência_Deve_Retornar_Quebra_Regra()
        {
            var art = ArtMultiplaMensalValidaParaGerarTituloFinanceiro();
            var criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia = CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1MultiplaMensal);
            criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia.EhValido = false;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaMultiplaMensal()).Returns(CriterioCobrancaMultiplaMensal());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_A_ART_Seja_De_Multipla_Mensal_E_O_Critério_De_Cobrança_Não_Possua_Faixa_De_Critério_De_Cobrança_Com_O_Valor_Do_Critério_De_Cobrança_Valor_Decimal_Para_Cálculo_Que_Utiliza_Faixa_Referência_Deve_Retornar_Quebra_Regra()
        {
            var art = ArtMultiplaMensalValidaParaGerarTituloFinanceiro();
            var criterioCobranca = CriterioCobrancaMultiplaMensal();
            criterioCobranca.Faixas.Clear();
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaMultiplaMensal());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1MultiplaMensal));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_A_ART_Seja_De_Multipla_Mensal_E_O_Critério_De_Cobrança_Possua_Sem_Natureza_Financeira_E_Com_Faixa_De_Critério_De_Cobrança_Sem_Natureza_Financeira_Deve_Retornar_Quebra_Regra()
        {
            var art = ArtMultiplaMensalValidaParaGerarTituloFinanceiro();
            var criterioCobranca = CriterioCobrancaMultiplaMensal();
            criterioCobranca.NaturezaFinanceira = null;
            criterioCobranca.Faixas.ToList().ForEach(faixa => faixa.NaturezaFinanceira = null);
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaMultiplaMensal());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1MultiplaMensal));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_A_ART_Seja_Multipla_Mensal_E_O_Critério_De_Cobrança_De_Taxa_Miníma_Não_Possua_Valor_Preenchido_Deve_Retornar_Quebra_Regra()
        {
            var art = ArtMultiplaMensalValidaParaGerarTituloFinanceiro();
            art.Profissional.Enderecos.Clear();
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaMultiplaMensal());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1MultiplaMensal));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_A_ART_Seja_De_Multipla_Mensal_E_Possua_Convênio_Para_Empresa_Contratada_Informado_E_O_Valor_Total_Seja_Menor_Que_O_Valor_Do_Convênio_O_Valor_Do_Título_Financeiro_Deve_Ser_O_Valor_Do_Convênio()
        {
            var art = ArtMultiplaMensalValidaParaGerarTituloFinanceiro();
            var empresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .Criar();
            var convenio = ConvenioBuilder
                .CriarUmNovoConvenio()
                .ComConvenioID(10)
                .ComEmpresaContratada(empresaContratada)
                .ComValorReferenciaContrato(100)
                .Criar();
            art.Contratantes.First().ObraServicoArtMultiplaMensal.Convenio = convenio;
            art.Contratantes.First().ObraServicoArtMultiplaMensal.ConvenioID = convenio.ConvenioID;
            var novoContratante = art.Contratantes.First().Clone();
            novoContratante.ContratanteArtID = 157;
            art.Contratantes.Add(novoContratante);
            var criterioCobranca = CriterioCobrancaMultiplaMensal();
            criterioCobranca.Faixas.First().Valor -= 1;
            var criterioCobrancaParaUtilizarConvenio = CriterioCobrancaMultiplaMensal();
            var valorConvenio = criterioCobrancaParaUtilizarConvenio.ObterValorPelaFaixa(convenio.ValorReferenciaContrato ?? 0);
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(criterioCobrancaParaUtilizarConvenio);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1MultiplaMensal));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(valorConvenio, art.TituloFinanceiro.Valor);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_A_ART_Seja_De_Multipla_Mensal_E_Possua_Convênio_Para_Empresa_Contratada_Informado_E_O_Valor_Total_Seja_Maior_Que_O_Valor_Do_Convênio_O_Valor_Do_Título_Financeiro_Deve_Ser_O_Valor_Total()
        {
            var art = ArtMultiplaMensalValidaParaGerarTituloFinanceiro();
            var empresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .Criar();
            var convenio = ConvenioBuilder
                .CriarUmNovoConvenio()
                .ComConvenioID(10)
                .ComEmpresaContratada(empresaContratada)
                .ComValorReferenciaContrato(100)
                .Criar();
            art.Contratantes.First().ObraServicoArtMultiplaMensal.Convenio = convenio;
            art.Contratantes.First().ObraServicoArtMultiplaMensal.ConvenioID = convenio.ConvenioID;
            var novoContratante = art.Contratantes.First().Clone();
            novoContratante.ContratanteArtID = 157;
            art.Contratantes.Add(novoContratante);
            var criterioCobranca = CriterioCobrancaMultiplaMensal();
            var criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia = CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1MultiplaMensal);
            var valorTotal = decimal.Round(criterioCobranca.ObterFaixaPeloIntervalo(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia.Valor ?? 0).Valor * art.Contratantes.Count, 2);
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaMultiplaMensal());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(valorTotal, art.TituloFinanceiro.Valor);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_A_ART_Seja_De_Multipla_Mensal_E_O_Valor_Total_Seja_Menor_Que_O_Valor_Da_Taxa_Miníma_O_Valor_Do_Título_Financeiro_Deve_Ser_O_Valor_Da_Taxa_Miníma()
        {
            var art = ArtMultiplaMensalValidaParaGerarTituloFinanceiro();
            var novoContratante = art.Contratantes.First().Clone();
            novoContratante.ContratanteArtID = 157;
            art.Contratantes.Add(novoContratante);
            var criterioCobrancaTaxaMinima = CriterioCobrancaArtTaxaMinimaAtual();
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaMultiplaMensal()).Returns(CriterioCobrancaMultiplaMensal());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(criterioCobrancaTaxaMinima);
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1MultiplaMensal));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(criterioCobrancaTaxaMinima.Valor, art.TituloFinanceiro.Valor);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_A_ART_Seja_De_Multipla_Mensal_E_O_Valor_Total_Seja_Maior_Que_O_Valor_Da_Taxa_Miníma_O_Valor_Do_Título_Financeiro_Deve_Ser_O_Valor_Total()
        {
            var art = ArtMultiplaMensalValidaParaGerarTituloFinanceiro();
            var novoContratante = art.Contratantes.First().Clone();
            novoContratante.ContratanteArtID = 157;
            art.Contratantes.Add(novoContratante);
            var criterioCobranca = CriterioCobrancaMultiplaMensal();
            var criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia = CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1MultiplaMensal);
            var valorTotal = decimal.Round(criterioCobranca.ObterFaixaPeloIntervalo(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia.Valor ?? 0).Valor * art.Contratantes.Count, 2);
            var criterioCobrancaTaxaMinima = CriterioCobrancaArtTaxaMinimaAtual();
            criterioCobrancaTaxaMinima.Valor = valorTotal - 1;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaMultiplaMensal());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(criterioCobrancaTaxaMinima);
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(valorTotal, art.TituloFinanceiro.Valor);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_A_ART_Seja_De_Multipla_Mensal_Em_Que_O_Contratante_Não_Possua_Convênio_Por_Empresa_Contratada_E_A_Empresa_Contratada_Seja_Orgão_Governamental_E_O_Valor_Total_Seja_Maior_Que_A_Taxa_Miníma_O_Valor_Do_Título_Financeiro_Deve_Ser_O_Valor_Da_Taxa_Miníma()
        {
            var art = ArtMultiplaMensalValidaParaGerarTituloFinanceiro();
            var criterioCobranca = CriterioCobrancaMultiplaMensal();
            var criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia = CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1MultiplaMensal);
            var valorIndividual = criterioCobranca.ObterFaixaPeloIntervalo(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia.Valor ?? 0).Valor;
            var criterioTaxaMinima = CriterioCobrancaArtTaxaMinimaAtual();
            criterioTaxaMinima.Valor = valorIndividual - 1;
            var empresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(10)
                .ComTipoEmpresa(ETipoEmpresa.Órgão_Governamental)
                .Criar();
            art.EmpresaContratada = empresaContratada;
            art.EmpresaContratadaID = empresaContratada.PessoaID;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaMultiplaMensal());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(criterioTaxaMinima);
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(criterioTaxaMinima.Valor, art.TituloFinanceiro.Valor);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Realizado_Em_Que_A_ART_Seja_De_Multipla_Mensal_Os_Valores_Individuais_Devem_Estar_Preenchidos_E_Devem_Ser_Maiores_Que_Zero()
        {
            var art = ArtMultiplaMensalValidaParaGerarTituloFinanceiro();
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaMultiplaMensal()).Returns(CriterioCobrancaMultiplaMensal());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1MultiplaMensal));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.Contratantes.All(contratante => contratante.ObraServicoArtMultiplaMensal.ValorArtIndividual.HasValue && contratante.ObraServicoArtMultiplaMensal.ValorArtIndividual > 0));
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Realizado_Em_Que_A_ART_Seja_De_Multipla_Mensal_Em_Que_A_Empresa_Contratada_Possua_Restrição_De_Mandado_De_Segurança_Que_Impede_Cobrança_De_ART_O_Saldo_Do_Título_Financeiro_Deve_Ser_Zero()
        {
            var art = ArtMultiplaMensalValidaParaGerarTituloFinanceiro();
            var restricao = RestricaoBuilder
                .CriarUmaNovaRestricao()
                .ComTipoRestricao(ETipoRestricao.Decisão_Judicial________Impede_cobrança_ART)
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .Criar();
            var empresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(10)
                .Criar();
            empresaContratada.Restricoes.Add(restricao);
            art.EmpresaContratada = empresaContratada;
            art.EmpresaContratadaID = empresaContratada.PessoaID;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaMultiplaMensal()).Returns(CriterioCobrancaMultiplaMensal());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1MultiplaMensal));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(0, art.TituloFinanceiro.Saldo);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Realizado_Em_Que_A_ART_Seja_De_Multipla_Mensal_Em_Que_A_Empresa_Contratada_Possua_Restrição_De_Mandado_De_Segurança_Que_Impede_Cobrança_De_ART_O_Total_De_Parcelas_Do_Título_Financeiro_Deve_Ser_Zero()
        {
            var art = ArtMultiplaMensalValidaParaGerarTituloFinanceiro();
            var restricao = RestricaoBuilder
                .CriarUmaNovaRestricao()
                .ComTipoRestricao(ETipoRestricao.Decisão_Judicial________Impede_cobrança_ART)
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .Criar();
            var empresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(10)
                .Criar();
            empresaContratada.Restricoes.Add(restricao);
            art.EmpresaContratada = empresaContratada;
            art.EmpresaContratadaID = empresaContratada.PessoaID;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaMultiplaMensal()).Returns(CriterioCobrancaMultiplaMensal());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1MultiplaMensal));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(0, art.TituloFinanceiro.TotalParcelas);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Realizado_Em_Que_A_ART_Seja_De_Multipla_Mensal_Em_Que_A_Empresa_Contratada_Possua_Restrição_De_Mandado_De_Segurança_Que_Impede_Cobrança_De_ART_Os_Valores_Individuais_Devem_Ser_Zero()
        {
            var art = ArtMultiplaMensalValidaParaGerarTituloFinanceiro();
            var restricao = RestricaoBuilder
                .CriarUmaNovaRestricao()
                .ComTipoRestricao(ETipoRestricao.Decisão_Judicial________Impede_cobrança_ART)
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .Criar();
            var empresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(10)
                .Criar();
            empresaContratada.Restricoes.Add(restricao);
            art.EmpresaContratada = empresaContratada;
            art.EmpresaContratadaID = empresaContratada.PessoaID;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaMultiplaMensal()).Returns(CriterioCobrancaMultiplaMensal());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1MultiplaMensal));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.Contratantes.All(contratante => contratante.ObraServicoArtMultiplaMensal.ValorArtIndividual == 0));
        }

        private Art ArtMultiplaMensalValidaParaGerarTituloFinanceiro()
        {
            var multiplaMensal = ObraServicoArtMultiplaMensalBuilder
                .CriarUmaNovaArtDeObraServico()
                .ComContratanteArtID(10)
                .ComDataInicio(Today.AddDays(-50))
                .ComNumeroDocumento("1564646")
                .ComPrevisaoTermino(Today)
                .ComValorContrato(1520)
                .Criar();
            var contratante = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComCpfCnpjContratante("42818463360")
                .ComNomeContratante("Teste")
                .ComContratanteArtID(multiplaMensal.ContratanteArtID)
                .ComMultiplaMensal(multiplaMensal)
                .Criar();
            multiplaMensal.ContratanteArt = contratante;
            return ArtBuilder
                .CriarUmaNovaArt()
                .ComTipoArt(ETipoArt.MULTIPLA_MENSAL)
                .AdicionarContratante(contratante)
                .ComProfissional(ProfissionalSistemaValido())
                .Criar();
        }
        private CriterioCobranca CriterioCobrancaMultiplaMensal()
        {
            return CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(10)
                .ComAnoReferencia(Today.Year)
                .ComTabelaFaixaReferencia("TabelaFaixaReferencia")
                .ComCampoRetornoFaixaReferencia("CampoRetornoFaixaReferencia")
                .ComCampoPrimaryKeyFaixaReferencia("CampoPrimaryKeyFaixaReferencia")
                .ComFaixasParaArtMultiplaMensal(Today.Year, _valorFaixa1MultiplaMensal, _valorFaixa2MultiplaMensal, _valorFaixa3MultiplaMensal, _valorFaixa4MultiplaMensal, _valorFaixa5MultiplaMensal, _valorFaixa6MultiplaMensal, _valorFaixa7MultiplaMensal, _valorFaixa8MultiplaMensal, _valorFaixa9MultiplaMensal, _valorFaixa10MultiplaMensal)
                .Criar();
        }
    }
}