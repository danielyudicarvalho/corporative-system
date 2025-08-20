namespace Test.Logic.Modules.Service.Financeiro.Art
{
    using Builders.Art;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaJuridica;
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
    using static System.DateTime;

    [TestFixture]
    public partial class GerarTituloFinanceiroArtTest
    {
        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_A_ART_Seja_De_Cargo_Função_Em_Que_O_Tipo_Do_Critério_De_Cobrança_Da_ART_Seja_Cargo_ou_Função_E_O_Critério_Não_Possua_O_Campo_Valor_Preenchido_Deve_Retornar_Quebra_Regra()
        {
            var art = ArtCargoFuncaoValidaParaGerarTituloFinanceiro();
            var criterioCobranca = CriterioCobrancaCargoFuncao();
            criterioCobranca.Valor = null;
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaCargoFuncao());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Em_Que_A_ART_Seja_De_Cargo_Função_Em_Que_O_Contratante_Não_Possua_Convênio_Por_Empresa_Contratada_E_Contratante_Seja_Orgão_Governamental_E_O_Valor_Total_Seja_Maior_Que_A_Taxa_Miníma_O_Valor_Do_Título_Financeiro_Deve_Ser_O_Valor_Da_Taxa_Miníma()
        {
            var art = ArtCargoFuncaoValidaParaGerarTituloFinanceiro();
            var criterioCobranca = CriterioCobrancaCargoFuncao();
            var criterioTaxaMinima = CriterioCobrancaArtTaxaMinimaAtual();
            criterioTaxaMinima.Valor = criterioCobranca.Valor - 1;
            var pessoaJuridica = PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComTipoEmpresa(ETipoEmpresa.Órgão_Governamental)
                .ComEnderecoDeCorrespondecia()
                .Criar();
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca).Returns(CriterioCobrancaCargoFuncao());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(criterioTaxaMinima);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());
            _pessoaRepository.Setup(_ => _.ObterPorCpfCnpj(It.IsAny<string>())).Returns(pessoaJuridica);

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(criterioTaxaMinima.Valor, art.TituloFinanceiro.Valor);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Realizado_Em_Que_A_ART_Seja_De_Cargo_Função_Em_Que_O_Contratante_Possua_Restrição_De_Mandado_De_Segurança_Que_Impede_Cobrança_De_ART_O_Saldo_Do_Título_Financeiro_Deve_Ser_Zero()
        {
            var art = ArtCargoFuncaoValidaParaGerarTituloFinanceiro();
            var restricao = RestricaoBuilder
                .CriarUmaNovaRestricao()
                .ComTipoRestricao(ETipoRestricao.Decisão_Judicial________Impede_cobrança_ART)
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .Criar();
            var pessoaJuridica = PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComEnderecoDeCorrespondecia()
                .Criar();
            pessoaJuridica.Restricoes.Add(restricao);
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaCargoFuncao()).Returns(CriterioCobrancaCargoFuncao());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());
            _pessoaRepository.Setup(_ => _.ObterPorCpfCnpj(It.IsAny<string>())).Returns(pessoaJuridica);

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(0, art.TituloFinanceiro.Saldo);
        }

        [Test]
        public void Dado_Gerar_Título_Financeiro_Realizado_Em_Que_A_ART_Seja_De_Cargo_Função_Em_Que_O_Contratante_Possua_Restrição_De_Mandado_De_Segurança_Que_Impede_Cobrança_De_ART_O_Total_De_Parcelas_Do_Título_Financeiro_Deve_Ser_Zero()
        {
            var art = ArtCargoFuncaoValidaParaGerarTituloFinanceiro();
            var restricao = RestricaoBuilder
                .CriarUmaNovaRestricao()
                .ComTipoRestricao(ETipoRestricao.Decisão_Judicial________Impede_cobrança_ART)
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .Criar();
            var pessoaJuridica = PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComTipoEmpresa(ETipoEmpresa.Órgão_Governamental)
                .ComEnderecoDeCorrespondecia()
                .Criar();
            pessoaJuridica.Restricoes.Add(restricao);
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaCargoFuncao()).Returns(CriterioCobrancaCargoFuncao());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioArtTaxaMinimaAtual()).Returns(CriterioCobrancaArtTaxaMinimaAtual());
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoArt);
            _boletoService.Setup(_ => _.GerarBoleto(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(Boleto());
            _pessoaRepository.Setup(_ => _.ObterPorCpfCnpj(It.IsAny<string>())).Returns(pessoaJuridica);

            art = _service.GerarTitulo(art, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(0, art.TituloFinanceiro.TotalParcelas);
        }

        private Art ArtCargoFuncaoValidaParaGerarTituloFinanceiro()
        {
            var vinculoContratual = VinculoContratualBuilder
                .CriarUmaNovaArtDeCargoFuncao()
                .ComDataInicio(Today.AddDays(-50))
                .ComPrevisaoTermino(Today)
                .ComContratanteArtID(10)
                .Criar();
            var contratante = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComCpfCnpjContratante("42818463360")
                .ComNomeContratante("Teste")
                .ComContratanteArtID(vinculoContratual.ContratanteArtID)
                .ComCargoFuncao(vinculoContratual)
                .Criar();
            vinculoContratual.ContratanteArt = contratante;
            return ArtBuilder
                .CriarUmaNovaArt()
                .ComTipoArt(ETipoArt.CARGO__FUNÇÃO)
                .AdicionarContratante(contratante)
                .ComProfissional(ProfissionalSistemaValido())
                .Criar();
        }
        private CriterioCobranca CriterioCobrancaCargoFuncao()
        {
            var naturezaFinanceira = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(157)
                .ComDebitoPlanoContasContabilID(10)
                .ComCreditoPlanoContasContabilID(10)
                .Criar();
            return CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(10)
                .ComAnoReferencia(Today.Year)
                .ComValor(80)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .Criar();
        }
    }
}