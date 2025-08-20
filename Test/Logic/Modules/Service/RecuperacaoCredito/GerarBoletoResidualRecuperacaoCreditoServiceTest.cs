namespace Test.Logic.Modules.Service.RecuperacaoCredito
{
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.RecuperacaoCredito;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Service.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Services.RecuperacaoCredito;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GerarBoletoResidualRecuperacaoCreditoServiceTest
    {
        private readonly IGerarBoletoResidualRecuperacaoCreditoService _service;
        private readonly Mock<IRecuperacaoCreditoRepository> _repository;
        private readonly Mock<IBoletoService> _boletoService;
        private readonly UsuarioLogado _usuarioLogado;
        private readonly DateTime _dataLimiteDebito = new DateTime(2018, (int)EMes.DEZEMBRO, 31);

        public GerarBoletoResidualRecuperacaoCreditoServiceTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "94235276808", Email = "email@gmail.com", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };
            _repository = new Mock<IRecuperacaoCreditoRepository>();
            var feriadoRepository = new Mock<IFeriadoRepository>();
            _boletoService = new Mock<IBoletoService>();

            feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today);
            _repository.Setup(_ => _.Atualizar(It.IsAny<RecuperacaoCredito>())).Returns(true);

            _service = new GerarBoletoResidualRecuperacaoCreditoService(_repository.Object, feriadoRepository.Object, _boletoService.Object);
        }

        [Test]
        public void Dado_Gerar_Boleto_Residual_Em_Que_A_Recuperação_De_Crédito_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Gerar_Boleto_Residual()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var recuperacaoCredito = _service.GerarBoletoResidual(1, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Boleto_Residual_Realizado_O_Método_GerarBoletoBloqueandoImpressaoManutencao_Da_Service_Do_Boleto_Deve_Ser_Executado()
        {
            var recuperacaoCredito = RecuperacaoCreditoValida();
            var novasGuias = recuperacaoCredito.ParcelasAtivas.First(p => !p.ParcelaEstaPaga).Guias.Select(g => g.Clonar(_usuarioLogado.UsuarioID)).ToList();
            novasGuias.ToList().ForEach(g =>
            {
                g.ValorDesconto = null;
                g.DataVencimento = Today.AddMonths(1);
            });
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1)
                .Criar();
            boleto.Guias = novasGuias;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _boletoService.Setup(_ => _.GerarBoletoBloqueandoImpressaoManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(boleto);

            recuperacaoCredito = _service.GerarBoletoResidual(recuperacaoCredito.RecuperacaoCreditoID, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            _boletoService.Verify(_ => _.GerarBoletoBloqueandoImpressaoManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }

        [Test]
        public void Dado_Gerar_Boleto_Residual_Realizado_O_Número_Da_Última_Parcela_Adicionada_Deve_Ser_A_Maior_Numeração_Existente_De_Parcelas_Mais_Um()
        {
            var recuperacaoCredito = RecuperacaoCreditoValida();
            var novasGuias = recuperacaoCredito.ParcelasAtivas.First(p => !p.ParcelaEstaPaga).Guias.Select(g => g.Clonar(_usuarioLogado.UsuarioID)).ToList();
            var numeroParcela = recuperacaoCredito.Parcelas.Max(p => p.NumeroParcela) + 1;
            novasGuias.ToList().ForEach(g =>
            {
                g.NumeroParcela = numeroParcela;
                g.ValorDesconto = null;
                g.DataVencimento = Today.AddMonths(1);
            });
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1)
                .Criar();
            boleto.Guias = novasGuias;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _boletoService.Setup(_ => _.GerarBoletoBloqueandoImpressaoManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(boleto);

            recuperacaoCredito = _service.GerarBoletoResidual(recuperacaoCredito.RecuperacaoCreditoID, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(numeroParcela, recuperacaoCredito.ParcelasAtivas.Max(p => p.NumeroParcela));
        }

        private RecuperacaoCredito RecuperacaoCreditoValida()
        {
            var contaCredito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("123456")
                .ComPlanoContasContabilID(1)
                .ComCodigoResumido("123")
                .ComNomeConta("Conta Crédito")
                .Criar();
            var contaDebito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("12345678")
                .ComPlanoContasContabilID(10)
                .ComCodigoResumido("1234")
                .ComNomeConta("Conta Débito")
                .Criar();
            var grupoParticionamento = GrupoParticionamentoBuilder
                .CriarUmNovoGrupoParticionamento()
                .ComNome("Grupo Particionamento")
                .ComGrupoParticionamentoID(1)
                .Criar();
            var naturezaFinanceira = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(1)
                .ComCreditoPlanoContasContabil(contaCredito)
                .ComDebitoPlanoContasContabil(contaDebito)
                .ComCreditoPlanoContasContabilOrcamentario(contaCredito)
                .ComDebitoPlanoContasContabilOrcamentario(contaDebito)
                .ComSituacao(ESituacao.ATIVO)
                .ComNaturezaFinanceira(ENaturezaFinanceiraValor.Receita)
                .ComGrupoParticionamento(grupoParticionamento)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________)
                .ComDescricao(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________)
                .ComCriterioCobrancaID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComQuantidadeDiasAVencer(10)
                .ComQuantidadeMaximaParcelamento(10)
                .ComValor(100)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            var guiaJurosMora = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(100)
                .ComDataVencimento(Today.AddDays(-1))
                .ComValorDeDesconto(10)
                .ComNumeroDeParcela(1)
                .ComExercicio(_dataLimiteDebito.Year)
                .ComCriterioCobranca(criterioCobranca)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .ComCreditoPlanoContasContabilID(contaCredito)
                .ComDebitoPlanoContasContabilID(contaDebito)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(2)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(100)
                .ComDataVencimento(Today.AddDays(-1))
                .ComNumeroDeParcela(1)
                .ComExercicio(_dataLimiteDebito.Year)
                .ComCriterioCobranca(criterioCobranca)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .ComCreditoPlanoContasContabilID(contaCredito)
                .ComDebitoPlanoContasContabilID(contaDebito)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(1)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(Today.AddDays(-1))
                .AdicionarGuia(guia)
                .AdicionarGuia(guiaJurosMora)
                .Criar();
            var parcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddDays(-1))
                .ComNumeroParcela(1)
                .ComValor(190)
                .AdicionarGuia(guia)
                .AdicionarGuia(guiaJurosMora)
                .Criar();
            var dividaAtiva = RecuperacaoCreditoDividaAtivaBuilder
                .CriarUmaNovaRecuperacaoCreditoDividaAtiva()
                .ComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA)
                .Criar();
            return RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Dívida_Ativa)
                .AdicionarParcela(parcela)
                .AdicionarDividaAtiva(dividaAtiva)
                .ComTitulo(titulo)
                .Criar();
        }
    }
}