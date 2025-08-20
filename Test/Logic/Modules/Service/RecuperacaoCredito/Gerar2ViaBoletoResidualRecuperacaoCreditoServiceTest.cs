namespace Test.Logic.Modules.Service.RecuperacaoCredito
{
    using System.Linq;
    using Test.Logic.Builders.Financeiro.Boleto;
    using Builders.Financeiro;
    using Builders.RecuperacaoCredito;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using System.Collections.Generic;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Financeiro;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class GerarBoletoResidualRecuperacaoCreditoServiceTest
    {

        [Test]
        public void Ao_Gerar_2_Via_Do_Boleto_Residual_Em_Que_A_Recuperacao_De_Credito_Nao_Exista_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var recuperacaoCredito = _service.Gerar2ViaBoletoResidual(1,Today, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2_Via_Do_Boleto_Residual_Em_Que_A_Recuperacao_De_Credito_Nao_Estiver_Ativa_Retornar_Quebra_De_Regra()
        {
            var recuperacao = RecuperacaoCreditoComBoletoResidualValida();
            recuperacao.SituacaoValorID = ESituacaoRecuperacaoCredito.ENCAMINHAR_PARA_DÍVIDA_ATIVA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacao);
            var recuperacaoCredito = _service.Gerar2ViaBoletoResidual(1, Today, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gerar_2_Via_Do_Boleto_Residual_Em_Que_A_Recuperacao_De_Credito_Nao_Possuir_Parcela_Vencida_Retornar_Quebra_De_Regra()
        {
            var recuperacao = RecuperacaoCreditoComBoletoResidualValida();
            recuperacao.ParcelasAtivas.First().DataVencimento = Today;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacao);
            var recuperacaoCredito = _service.Gerar2ViaBoletoResidual(1, Today, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gerar_2_Via_Do_Boleto_Residual_Em_Que_A_Recuperacao_De_Credito_Nao_Possuir_Boleto_Residual_Vencido_Retornar_Quebra_De_Regra()
        {
            var recuperacao = RecuperacaoCreditoComBoletoResidualValida();
            recuperacao.ParcelasAtivas.First().TipoParcelaValorID = ETipoRecuperacaoCreditoParcela.Termo_Confissão;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacao);
            var recuperacaoCredito = _service.Gerar2ViaBoletoResidual(1, Today, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2_Via_Do_Boleto_Residual_Em_Que_A_Recuperacao_De_Credito_E_Informar_Uma_Data_De_Vencimento_Menor_Que_A_Data_Atual_Retornar_Quebra_De_Regra()
        {
            var recuperacao = RecuperacaoCreditoComBoletoResidualValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacao);
            var recuperacaoCredito = _service.Gerar2ViaBoletoResidual(1, Today.AddDays(-1), _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2_Via_Do_Boleto_Residual_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var recuperacaoCredito = RecuperacaoCreditoComBoletoResidualValida();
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
            _boletoService.Setup(_ => _.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(),  It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(boleto);

            recuperacaoCredito = _service.Gerar2ViaBoletoResidual(recuperacaoCredito.RecuperacaoCreditoID,Today, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());

            _boletoService.Verify(_ => _.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(),  It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }

        private RecuperacaoCredito RecuperacaoCreditoComBoletoResidualValida()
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
                .PodendoGerarSegundaViaBoleto()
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
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            guia.Titulo = titulo;
            guiaJurosMora.Titulo = titulo;

            var parcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddDays(-1))
                .ComNumeroParcela(1)
                .ComValor(190)
                .ComTipoParcela(ETipoRecuperacaoCreditoParcela.Boleto_Residual)
                .AdicionarGuia(guia)
                .AdicionarGuia(guiaJurosMora)
                .ComBoleto(BoletoBuilder.CriarUmNovoBoleto()
                    .ComSituacao(ESituacaoBoleto.PENDENTE)
                    .ComValor(190)
                    .ComDataVencimento(Today.AddDays(-15))
                    .AdicionarGuia(guia)
                    .AdicionarGuia(guiaJurosMora)
                    .Criar())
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