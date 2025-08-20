namespace Test.Logic.Modules.Domain.RecuperacaoCredito
{
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.RecuperacaoCredito;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class RecuperacaoCreditoTest
    {
        [Test]
        public void Dado_Verifica_Se_Pode_Gerar_Boleto_Residual_De_Uma_Recuperação_De_Crédito_Que_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoResidual();
            recuperacaoCredito.SituacaoValorID = ESituacaoRecuperacaoCredito.CANCELADA;

            recuperacaoCredito.VerificaSePodeGerarBoletoResidual();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Gerar_Boleto_Residual_De_Uma_Recuperação_De_Crédito_Que_Não_Possua_Parcela_Vencida_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoResidual();
            recuperacaoCredito.ParcelasAtivas.ToList().ForEach(p => p.DataVencimento = Today);

            recuperacaoCredito.VerificaSePodeGerarBoletoResidual();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Gerar_Boleto_Residual_De_Uma_Recuperação_De_Crédito_Em_Que_As_Parcelas_Vencidas_Possuam_Pagamento_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoResidual();
            recuperacaoCredito.ParcelasAtivas.ToList().ForEach(p =>
            {
                p.DataVencimento = Today.AddDays(-1);
                p.DataPagamento = p.DataVencimento;
                p.ValorPago = p.Valor;
            });

            recuperacaoCredito.VerificaSePodeGerarBoletoResidual();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Gerar_Boleto_Residual_De_Uma_Recuperação_De_Crédito_Em_Que_Em_Que_O_Boleto_Residual_Já_Tenha_Sido_Gerado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoResidual();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1)
                .Criar();
            var parcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComNumeroParcela(1)
                .ComTipoParcela(ETipoRecuperacaoCreditoParcela.Boleto_Residual)
                .ComBoleto(boleto)
                .ComRecuperacaoCreditoParcelaID(10)
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .Criar();
            recuperacaoCredito.Parcelas.Add(parcela);

            recuperacaoCredito.VerificaSePodeGerarBoletoResidual();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Gerar_Boleto_Residual_De_Uma_Recuperação_De_Crédito_Valida_Para_Geração_De_Boleto_Residual_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoResidual();

            recuperacaoCredito.VerificaSePodeGerarBoletoResidual();

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Substituir_Guias_Gerando_Novas_Guias_Para_Geração_De_Boleto_Residual_As_Parcelas_Em_Aberto_Devem_Possuir_Guias_Substituidas()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoResidual();

            recuperacaoCredito.SubstituirGuiasGerandoNovasGuiasParaGeracaoDeBoletoResidual(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ParcelasAtivas.Where(p => !p.ParcelaEstaPaga).All(p => p.Guias.All(g => g.SituacaoValorID == ESituacaoGuia.SUBSTITUIDO)));
        }

        [Test]
        public void Dado_Substituir_Guias_Gerando_Novas_Guias_Para_Geração_De_Boleto_Residual_O_Título_Deve_Possuir_Guias_Ativas_Correspondente_As_Guias_Substituidas()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoResidual();

            recuperacaoCredito.SubstituirGuiasGerandoNovasGuiasParaGeracaoDeBoletoResidual(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Any());
            Assert.True(recuperacaoCredito.ParcelasAtivas.Where(p => !p.ParcelaEstaPaga).All(p => recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Any(g => g.GuiaSubstituidaID.HasValue && g.NumeroParcela == p.NumeroParcela)));
            Assert.True(recuperacaoCredito.ParcelasAtivas.Where(p => !p.ParcelaEstaPaga).All(p => p.Guias.Sum(g => g.Valor) == recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => g.GuiaSubstituidaID.HasValue && g.NumeroParcela == p.NumeroParcela).Sum(g => g.Valor)));
        }

        [Test]
        public void Dado_Substituir_Guias_Gerando_Novas_Guias_Para_Geração_De_Boleto_Residual_As_Novas_Guias_Ativas_Não_Devem_Possuir_Valor_De_Desconto()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoResidual();

            recuperacaoCredito.SubstituirGuiasGerandoNovasGuiasParaGeracaoDeBoletoResidual(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Any());
            Assert.True(recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).All(g => !g.ValorDesconto.HasValue));
        }

        [Test]
        public void Dado_Substituir_Guias_Gerando_Novas_Guias_Para_Geração_De_Boleto_Residual_O_Vencimento_Das_Novas_Guias_Deve_Ser_O_Dia_De_Hoje_Acrescido_De_Um_Mês()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoResidual();

            recuperacaoCredito.SubstituirGuiasGerandoNovasGuiasParaGeracaoDeBoletoResidual(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Any());
            Assert.True(recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).All(g => g.DataVencimento == Today.AddMonths(1)));
        }

        [Test]
        public void Dado_Gerar_Parcela_Boleto_Residual_Cancelando_Parcelas_Sem_Pagamento_As_Parcelas_Ativas_Que_Não_Estejam_Pagas_Da_Recuperação_De_Crédito_Devem_Ser_Substituídas()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoResidual();
            var parcelasCancelar = recuperacaoCredito.ParcelasAtivas.Where(p => !p.ParcelaEstaPaga).Select(p => p.RecuperacaoCreditoParcelaID).ToList();
            var boleto = BoletoResidual(recuperacaoCredito);

            recuperacaoCredito.GerarParcelaBoletoResidualCancelandoParcelasSemPagamento(boleto, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.Parcelas.Any(p => parcelasCancelar.Any(x => x == p.RecuperacaoCreditoParcelaID)));
            Assert.True(recuperacaoCredito.Parcelas.Where(p => parcelasCancelar.Any(x => x == p.RecuperacaoCreditoParcelaID)).All(p => p.SituacaoValorID == ESituacaoRecuperacaoCreditoParcela.SUBSTITUÍDA));
        }

        [Test]
        public void Dado_Gerar_Parcela_Boleto_Residual_Cancelando_Parcelas_Sem_Pagamento_As_Guias_Das_Parcelas_Ativas_Que_Não_Estejam_Pagas_Da_Recuperação_De_Crédito_Devem_Constar_Nas_Guias_Da_Parcela_Residual()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoResidual();
            var parcelasCancelar = recuperacaoCredito.ParcelasAtivas.Where(p => !p.ParcelaEstaPaga).ToList();
            var boleto = BoletoResidual(recuperacaoCredito);

            recuperacaoCredito.GerarParcelaBoletoResidualCancelandoParcelasSemPagamento(boleto, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ParcelasAtivas.Any(parcela => parcela.Guias.Any(guia => parcelasCancelar.Any(parcelaCancelar => parcelaCancelar.Guias.Any(guiaParcelaCancelar => guiaParcelaCancelar.NumeroParcela == guia.GuiaSubstituida.NumeroParcela)))));
        }

        [Test]
        public void Dado_Gerar_Parcela_Boleto_Residual_Cancelando_Parcelas_Sem_Pagamento_A_Recuperação_De_Crédito_Deve_Possuir_Uma_Parcela_Do_Tipo_Residual()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoResidual();
            var boleto = BoletoResidual(recuperacaoCredito);

            recuperacaoCredito.GerarParcelaBoletoResidualCancelandoParcelasSemPagamento(boleto, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ParcelasAtivas.Any(p => p.TipoParcelaValorID == ETipoRecuperacaoCreditoParcela.Boleto_Residual && p.NumeroParcela == 1));
        }

        [Test]
        public void Dado_Gerar_Parcela_Boleto_Residual_Cancelando_Parcelas_Sem_Pagamento_O_Campo_TotalParcelas_Da_Recuperação_De_Crédito_Deve_Ser_O_Total_De_Parcelas_Ativas()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoResidual();
            var boleto = BoletoResidual(recuperacaoCredito);

            recuperacaoCredito.GerarParcelaBoletoResidualCancelandoParcelasSemPagamento(boleto, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(recuperacaoCredito.ParcelasAtivas.Count(), recuperacaoCredito.TotalParcelas);
        }

        [Test]
        public void Dado_Gerar_Parcela_Boleto_Residual_Cancelando_Parcelas_Sem_Pagamento_O_Campo_TotalParcelas_Do_Título_Da_Recuperação_De_Crédito_Deve_Ser_O_Total_De_Parcelas_Ativas()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoResidual();
            var boleto = BoletoResidual(recuperacaoCredito);

            recuperacaoCredito.GerarParcelaBoletoResidualCancelandoParcelasSemPagamento(boleto, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(recuperacaoCredito.ParcelasAtivas.Count(), recuperacaoCredito.Titulo.TotalParcelas);
        }

        [Test]
        public void Dado_Gerar_Parcela_Boleto_Residual_Cancelando_Parcelas_Sem_Pagamento_O_Campo_SituaçãoPagamentoValorID_Da_Recuperação_De_Crédito_Deve_Ser_Inadimplente()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoResidual();
            var boleto = BoletoResidual(recuperacaoCredito);

            recuperacaoCredito.GerarParcelaBoletoResidualCancelandoParcelasSemPagamento(boleto, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPagamentoRecuperacaoCredito.INADIMPLENTE, recuperacaoCredito.SituacaoPagamentoValorID);
        }

        private RecuperacaoCredito RecuperacaoCreditoValidaParaGerarBoletoResidual()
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
                .ComDataVencimento(Today.AddMonths(-1))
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
                .ComDataVencimento(Today.AddMonths(-1))
                .ComNumeroDeParcela(1)
                .ComExercicio(_dataLimiteDebito.Year)
                .ComCriterioCobranca(criterioCobranca)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .ComCreditoPlanoContasContabilID(contaCredito)
                .ComDebitoPlanoContasContabilID(contaDebito)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .Criar();
            var guia2 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(3)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(100)
                .ComDataVencimento(Today.AddDays(-1))
                .ComNumeroDeParcela(2)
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
                .ComTotalDeParcelas(2)
                .ComValor(guia2.Valor + guia.Valor + guiaJurosMora.Valor)
                .ComSaldo(guia2.Valor + guia.Valor + guiaJurosMora.Valor)
                .AdicionarGuia(guia)
                .AdicionarGuia(guiaJurosMora)
                .AdicionarGuia(guia2)
                .Criar();
            var parcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComRecuperacaoCreditoParcelaID(10)
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(guia.DataVencimento)
                .ComNumeroParcela(guia.NumeroParcela)
                .ComValor(guia.Valor + guiaJurosMora.Valor)
                .AdicionarGuia(guia)
                .AdicionarGuia(guiaJurosMora)
                .Criar();
            var parcela2 = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComRecuperacaoCreditoParcelaID(11)
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(guia2.DataVencimento)
                .ComNumeroParcela(guia2.NumeroParcela)
                .ComValor(guia2.Valor)
                .AdicionarGuia(guia2)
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
                .AdicionarParcela(parcela2)
                .ComTotalParcelas(2)
                .AdicionarDividaAtiva(dividaAtiva)
                .ComTitulo(titulo)
                .Criar();
        }
        private Boleto BoletoResidual(RecuperacaoCredito recuperacaoCredito)
        {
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
            return boleto;
        }
    }
}