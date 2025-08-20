namespace Test.Logic.Modules.Service.RecuperacaoCredito.Passo3
{
    using Builders.Fiscalizacao.Ficha;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ParcelamentoRecuperacaoCreditoServiceTest
    {
        [Test]
        public void Dado_Salvar_Dados_Passo_3_De_Uma_Recuperação_De_Crédito_De_ProcessoAI_Em_Que_O_Critério_De_Cobrança_Não_Possua_Acréscimo_De_Juros_Não_Deve_Permitir_Salvar_Dados_Passo_3()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValida();
            var criterioCobranca = CriterioCobrancaValido();
            criterioCobranca.AcrescimosDecrescimos.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Uma_Recuperação_De_Crédito_De_ProcessoAI_O_Campo_Exercício_Das_Guias_Devem_Corresponder_Ao_Ano_Do_ProcessoAI()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).All(g => g.Exercicio == recuperacaoCredito.ProcessoAIAno));
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Uma_Recuperação_De_Crédito_De_ProcessoAI_A_Somatória_Das_Guias_Que_Não_Tem_O_Campo_AcrescimoDecrescimoID_Preenchido_Deve_Ser_O_Valor_Devido_Da_Recuperação_De_Crédito()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(recuperacaoCredito.ValorDevido, recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => !g.AcrescimoDecrescimoID.HasValue).Select(x => x.Valor).DefaultIfEmpty(0).Sum());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Uma_Recuperação_De_Crédito_De_ProcessoAI_A_Somatória_Das_Guias_Que_Tem_O_Campo_AcrescimoDecrescimoID_Preenchido_Deve_Ser_O_Valor_Total_De_Juros_Da_Recuperação_De_Crédito_Com_Desconto()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValida();
            var valorJurosMora = recuperacaoCredito.ValorTotalJuros ?? 0;
            var valorJurosMoraComDesconto = CalcularValorDescontoJurosMora(valorJurosMora, QuantidadeDeParcelas);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(valorJurosMoraComDesconto, recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => g.AcrescimoDecrescimoID.HasValue).Select(x => x.Valor - (x.ValorDesconto ?? 0)).DefaultIfEmpty(0).Sum());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_De_Uma_Recuperação_De_Crédito_De_ProcessoAI_O_Valor_Do_Título_Deve_Ser_O_Valor_Devido_Somado_Com_O_Valor_Total_de_Juros_Da_Recuperação_De_Crédito()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValida();
            var valorTotal = (recuperacaoCredito.ValorDevido ?? 0) + (recuperacaoCredito.ValorTotalJuros ?? 0);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(valorTotal, recuperacaoCredito.Titulo.Valor);
            Assert.AreEqual(valorTotal, recuperacaoCredito.Titulo.Saldo);
        }

        private RecuperacaoCredito RecuperacaoCreditoProcessoAIValida()
        {
            var penalidade = PenalidadeBuilder
                .CriarUmaNovaPenalidade()
                .ComPenalidadeID(Guid.NewGuid().GetHashCode())
                .ComNome("Penalidade")
                .ComSituacao(ESituacao.ATIVO)
                .ComTipoCriterioCobrancaMaximoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF.Multa________PF________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaMaximoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaMinimoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF.Multa________PF________Alínea_A________Grau_Mínimo)
                .ComTipoCriterioCobrancaMinimoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Mínimo)
                .Criar();
            var recuperacaoCredito = RecuperacaoCreditoValida();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração;
            recuperacaoCredito.ProcessoAINumero = $"{Today.Year}{Guid.NewGuid().GetHashCode()}";
            recuperacaoCredito.ProcessoAIDataUltimoJulgamento = _dataLimiteDebito.AddDays(-10);
            recuperacaoCredito.ProcessoAIAno = _dataLimiteDebito.Year;
            recuperacaoCredito.ProcessoAIPenalidade = penalidade;
            recuperacaoCredito.ProcessoAIPenalidadeID = penalidade.PenalidadeID;
            recuperacaoCredito.ProcessoAISituacaoPenalidadeValorID = ESituacaoPenalidadeRecuperacaoCreditoProcessoAI.Manter_em_grau_mínimo;
            return recuperacaoCredito;
        }
    }
}