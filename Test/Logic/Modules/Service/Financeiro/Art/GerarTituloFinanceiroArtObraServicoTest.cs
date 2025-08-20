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
        private readonly decimal _valorFaixa1ObraServico = new decimal(82.94);
        private readonly decimal _valorFaixa2ObraServico = new decimal(145.15);
        private readonly decimal _valorFaixa3ObraServico = new decimal(218.54);

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_A_ART_Seja_De_Obra_Serviço_E_O_Tipo_Do_Critério_De_Cobrança_Da_ART_Seja_Vinculada_E_O_Critério_Não_Possua_O_Campo_Valor_Preenchido_Deve_Retornar_Quebra_Regra()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            art.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.COAUTORIA_VINCULADA;
            var criterioCobranca = CriterioCobrancaObraServico();
            criterioCobranca.Valor = null;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_A_ART_Seja_De_Obra_Serviço_E_O_Critério_De_Cobrança_Não_Possua_O_Campo_TabelaFaixaReferencia_Preenchido_Deve_Retornar_Quebra_Regra()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            var criterioCobranca = CriterioCobrancaObraServico();
            criterioCobranca.TabelaFaixaReferencia = null;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_A_ART_Seja_De_Obra_Serviço_E_O_Critério_De_Cobrança_Não_Possua_O_Campo_CampoRetornoFaixaReferencia_Preenchido_Deve_Retornar_Quebra_Regra()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            var criterioCobranca = CriterioCobrancaObraServico();
            criterioCobranca.CampoRetornoFaixaReferencia = null;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_A_ART_Seja_De_Obra_Serviço_E_O_Critério_De_Cobrança_Não_Possua_O_Campo_CampoPrimaryKeyFaixaReferencia_Preenchido_Deve_Retornar_Quebra_Regra()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            var criterioCobranca = CriterioCobrancaObraServico();
            criterioCobranca.CampoPrimaryKeyFaixaReferencia = null;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_A_ART_Seja_De_Obra_Serviço_E_Não_Seja_Possível_Obter_O_Critério_De_Cobrança_Valor_Decimal_Para_Cálculo_Que_Utiliza_Faixa_Referência_Deve_Retornar_Quebra_Regra()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            var criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia = CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico);
            criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia.EhValido = false;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_A_ART_Seja_De_Obra_Serviço_E_O_Critério_De_Cobrança_Não_Possua_Faixa_De_Critério_De_Cobrança_Com_O_Valor_Do_Critério_De_Cobrança_Valor_Decimal_Para_Cálculo_Que_Utiliza_Faixa_Referência_Deve_Retornar_Quebra_Regra()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            var criterioCobranca = CriterioCobrancaObraServico();
            criterioCobranca.Faixas.Clear();
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_A_ART_Seja_De_Obra_Serviço_E_O_Critério_De_Cobrança_Possua_Sem_Natureza_Financeira_E_Com_Faixa_De_Critério_De_Cobrança_Sem_Natureza_Financeira_Deve_Retornar_Quebra_Regra()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            var criterioCobranca = CriterioCobrancaObraServico();
            criterioCobranca.NaturezaFinanceira = null;
            criterioCobranca.Faixas.ToList().ForEach(faixa => faixa.NaturezaFinanceira = null);
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Realizado_Em_Que_A_ART_Seja_De_Obra_Serviço_E_Possua_Convênio_Informado_E_O_Valor_Individual_Seja_Menor_Que_O_Valor_Do_Critério_De_Taxa_Miníma_O_Valor_Do_Título_Financeiro_Deve_Ser_O_Valor_Individual()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            var convenio = ConvenioBuilder
                .CriarUmNovoConvenio()
                .ComConvenioID(10)
                .ComValorReferenciaContrato(100)
                .Criar();
            art.Contratantes.First().ObraServicoArt.Convenio = convenio;
            art.Contratantes.First().ObraServicoArt.ConvenioID = convenio.ConvenioID;
            var criterioCobranca = CriterioCobrancaObraServico();
            var criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia = CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico);
            var valorIndividual = criterioCobranca.ObterFaixaPeloIntervalo(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia.Valor ?? 0).Valor;
            var criterioTaxaMinima = CriterioCobrancaArtTaxaMinimaAtual();
            criterioTaxaMinima.Valor = valorIndividual + 10;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(criterioTaxaMinima);
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(valorIndividual, art.TituloFinanceiro.Valor);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Realizado_Em_Que_A_ART_Seja_De_Obra_Serviço_E_Possua_Convênio_Informado_E_O_Valor_Individual_Seja_Maior_Que_O_Valor_Do_Critério_De_Taxa_Miníma_O_Valor_Do_Título_Financeiro_Deve_Ser_O_Valor_Do_Critério_De_Taxa_Miníma()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            var convenio = ConvenioBuilder
                .CriarUmNovoConvenio()
                .ComConvenioID(10)
                .ComValorReferenciaContrato(100)
                .Criar();
            art.Contratantes.First().ObraServicoArt.Convenio = convenio;
            art.Contratantes.First().ObraServicoArt.ConvenioID = convenio.ConvenioID;
            var criterioTaxaMinima = CriterioCobrancaArtTaxaMinimaAtual();
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(criterioTaxaMinima);
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(criterioTaxaMinima.Valor, art.TituloFinanceiro.Valor);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Realizado_Em_Que_A_ART_Seja_De_Obra_Serviço_E_Possua_Convênio_Para_Empresa_Contratada_Informado_E_O_Valor_Individual_Seja_Maior_Que_O_Valor_Do_Convênio_O_Valor_Do_Título_Financeiro_Deve_Ser_O_Valor_Do_Convênio()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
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
            art.Contratantes.First().ObraServicoArt.Convenio = convenio;
            art.Contratantes.First().ObraServicoArt.ConvenioID = convenio.ConvenioID;
            var criterioCobrancaParaUtilizarConvenio = CriterioCobrancaObraServico();
            criterioCobrancaParaUtilizarConvenio.Faixas.First().Valor -= 10;
            var valorConvenio = criterioCobrancaParaUtilizarConvenio.ObterValorPelaFaixa(convenio.ValorReferenciaContrato ?? 0);
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(criterioCobrancaParaUtilizarConvenio);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(valorConvenio, art.TituloFinanceiro.Valor);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Realizado_Em_Que_A_ART_Seja_De_Obra_Serviço_E_Possua_Convênio_Para_Empresa_Contratada_Informado_E_O_Valor_Individual_Seja_Menor_Que_O_Valor_Do_Convênio_O_Valor_Do_Título_Financeiro_Deve_Ser_O_Valor_Individual()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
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
            art.Contratantes.First().ObraServicoArt.Convenio = convenio;
            art.Contratantes.First().ObraServicoArt.ConvenioID = convenio.ConvenioID;
            var criterioCobrancaParaUtilizarConvenio = CriterioCobrancaObraServico();
            criterioCobrancaParaUtilizarConvenio.Faixas.First().Valor += 10;
            var criterioCobranca = CriterioCobrancaObraServico();
            var criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia = CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico);
            var valorIndividual = criterioCobranca.ObterFaixaPeloIntervalo(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia.Valor ?? 0).Valor;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(criterioCobrancaParaUtilizarConvenio);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(valorIndividual, art.TituloFinanceiro.Valor);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Realizado_Em_Que_A_ART_Seja_De_Obra_Serviço_E_Seja_De_Perícia_Judicial_O_Valor_Do_Título_Financeiro_Deve_Ser_O_Valor_Do_Critério_De_Taxa_Miníma()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            art.Contratantes.First().ObraServicoArt.EhPericiaJudicial = true;
            var criterioTaxaMinima = CriterioCobrancaArtTaxaMinimaAtual();
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(criterioTaxaMinima);
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(criterioTaxaMinima.Valor, art.TituloFinanceiro.Valor);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Realizado_Em_Que_A_ART_Seja_De_Obra_Serviço_Em_Que_O_Contratante_Não_Possua_Convênio_Por_Empresa_Contratada_E_A_Empresa_Contratada_Seja_Orgão_Governamental_E_O_Valor_Total_Seja_Maior_Que_A_Taxa_Miníma_O_Valor_Do_Título_Financeiro_Deve_Ser_O_Valor_Da_Taxa_Miníma()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
            var criterioCobranca = CriterioCobrancaObraServico();
            var criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia = CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico);
            var valorIndividual = criterioCobranca.ObterFaixaPeloIntervalo(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia.Valor ?? 0).Valor;
            var criterioTaxaMinima = CriterioCobrancaArtTaxaMinimaAtual();
            criterioTaxaMinima.Valor = valorIndividual - 10;
            var empresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(10)
                .ComTipoEmpresa(ETipoEmpresa.Órgão_Governamental)
                .Criar();
            art.EmpresaContratada = empresaContratada;
            art.EmpresaContratadaID = empresaContratada.PessoaID;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(criterioTaxaMinima);
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(criterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(criterioTaxaMinima.Valor, art.TituloFinanceiro.Valor);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Realizado_Em_Que_A_ART_Seja_De_Obra_Serviço_Em_Que_A_Empresa_Contratada_Possua_Restrição_De_Mandado_De_Segurança_Que_Impede_Cobrança_De_ART_O_Saldo_Do_Título_Financeiro_Deve_Ser_Zero()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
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
        public void Dado_Gerar_Título_Financeiro_Realizado_Em_Que_A_ART_Seja_De_Obra_Serviço_Em_Que_A_Empresa_Contratada_Possua_Restrição_De_Mandado_De_Segurança_Que_Impede_Cobrança_De_ART_O_Total_De_Parcelas_Do_Título_Financeiro_Deve_Ser_Zero()
        {
            var art = ArtObraServicoValidaParaGerarTituloFinanceiro();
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
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico()).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _criterioCobrancaRepository.Setup(_ => _.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(CriterioCobrancaValorDecimalParaCalculoQueUtilizaFaixaReferencia(_valorFaixa1ObraServico));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(0, art.TituloFinanceiro.TotalParcelas);
        }

        private Art ArtObraServicoValidaParaGerarTituloFinanceiro()
        {
            var obraServico = ObraServicoArtBuilder
                .CriarUmaNovaObraServico()
                .ComNumeroContrato("123456")
                .ComCustoObraValorContrato(9000)
                .ComDataCelebracaoContrato(Today.AddDays(-10))
                .ComDataInicio(Today.AddDays(-9))
                .ComPrevisaoTermino(Today)
                .ComFinalidade("Finalidade")
                .ComNomeProprietario("Nome Proprietário")
                .ComCpfCnpjProprietario("63378735643")
                .ComTipoProprietario(ETipoContratante.PESSOA_FÍSICA)
                .ComContratanteArtID(10)
                .Criar();
            var contratante = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComCpfCnpjContratante("42818463360")
                .ComNomeContratante("Teste")
                .ComContratanteArtID(obraServico.ContratanteArtID)
                .ComObraServico(obraServico)
                .Criar();
            obraServico.ContratanteArt = contratante;
            return ArtBuilder
                .CriarUmaNovaArt()
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .ComTipoParticipacaoTecnica(ETipoParticipacaoTecnica.INDIVIDUAL)
                .AdicionarContratante(contratante)
                .ComProfissional(ProfissionalSistemaValido())
                .Criar();
        }
        private CriterioCobranca CriterioCobrancaObraServico()
        {
            return CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(10)
                .ComAnoReferencia(Today.Year)
                .ComTabelaFaixaReferencia("TabelaFaixaReferencia")
                .ComCampoRetornoFaixaReferencia("CampoRetornoFaixaReferencia")
                .ComCampoPrimaryKeyFaixaReferencia("CampoPrimaryKeyFaixaReferencia")
                .ComFaixasParaArtObraServico(Today.Year, _valorFaixa1ObraServico, _valorFaixa2ObraServico, _valorFaixa3ObraServico)
                .Criar();
        }
    }
}