namespace Test.Logic.Modules.Domain.RecuperacaoCredito
{
    using Builders.Fiscalizacao.Ficha;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using NUnit.Framework;
    using System;
    using static System.DateTime;

    [TestFixture]
    public partial class RecuperacaoCreditoTest
    {
        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Processo_AI_Em_Que_O_Campo_Número_Do_Processo_AI_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2Tela();
            recuperacaoCreditoTela.ProcessoAINumero = null;

            recuperacaoCredito.PreencherCamposProcessoAI(recuperacaoCreditoTela);
            recuperacaoCredito.SalvarDadosPasso2(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Processo_AI_Em_Que_O_Campo_Data_Do_Último_Julgamento_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2Tela();
            recuperacaoCreditoTela.ProcessoAIDataUltimoJulgamento = null;

            recuperacaoCredito.PreencherCamposProcessoAI(recuperacaoCreditoTela);
            recuperacaoCredito.SalvarDadosPasso2(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Processo_AI_Em_Que_O_Campo_Data_Do_Último_Julgamento_Seja_Maior_Que_A_Data_Limite_Do_Débito_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2Tela();
            recuperacaoCreditoTela.ProcessoAIDataUltimoJulgamento = recuperacaoCredito.Calendario.DataLimiteDebito.AddDays(1);

            recuperacaoCredito.PreencherCamposProcessoAI(recuperacaoCreditoTela);
            recuperacaoCredito.SalvarDadosPasso2(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Processo_AI_Em_Que_O_Campo_Valor_Devido_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2Tela();
            recuperacaoCreditoTela.ValorDevido = null;

            recuperacaoCredito.PreencherCamposProcessoAI(recuperacaoCreditoTela);
            recuperacaoCredito.SalvarDadosPasso2(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Processo_AI_Em_Que_O_Campo_Ano_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2Tela();
            recuperacaoCreditoTela.ProcessoAIAno = null;

            recuperacaoCredito.PreencherCamposProcessoAI(recuperacaoCreditoTela);
            recuperacaoCredito.SalvarDadosPasso2(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Processo_AI_Em_Que_O_Campo_Ano_Seja_Maior_Que_O_Exercício_Da_Data_Limite_Do_Débito_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2Tela();
            recuperacaoCreditoTela.ProcessoAIAno = recuperacaoCredito.Calendario.DataLimiteDebito.Year + 1;

            recuperacaoCredito.PreencherCamposProcessoAI(recuperacaoCreditoTela);
            recuperacaoCredito.SalvarDadosPasso2(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Processo_AI_Em_Que_O_Campo_PenalidadeID_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2Tela();
            recuperacaoCreditoTela.ProcessoAIPenalidadeID = null;

            recuperacaoCredito.PreencherCamposProcessoAI(recuperacaoCreditoTela);
            recuperacaoCredito.SalvarDadosPasso2(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Processo_AI_Em_Que_O_Campo_SituaçãoPenalidadeValorID_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2Tela();
            recuperacaoCreditoTela.ProcessoAISituacaoPenalidadeValorID = null;

            recuperacaoCredito.PreencherCamposProcessoAI(recuperacaoCreditoTela);
            recuperacaoCredito.SalvarDadosPasso2(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_2_De_Uma_Recuperação_De_Crédito_De_Processo_AI_Em_Que_A_Penalidade_Informada_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            var recuperacaoCreditoTela = RecuperacaoCreditoPasso2Tela();
            recuperacaoCreditoTela.ProcessoAIPenalidade = null;

            recuperacaoCredito.PreencherCamposProcessoAI(recuperacaoCreditoTela);
            recuperacaoCredito.SalvarDadosPasso2(_usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        private RecuperacaoCredito RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso2();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração;
            recuperacaoCredito.ValorDevido = 1200;
            recuperacaoCredito.ProcessoAINumero = $"{Today.Year}{Guid.NewGuid().GetHashCode()}";
            recuperacaoCredito.ProcessoAIDataUltimoJulgamento = _dataLimiteDebito.AddDays(-10);
            recuperacaoCredito.ProcessoAIAno = _dataLimiteDebito.Year;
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
            recuperacaoCredito.ProcessoAIPenalidadeID = penalidade.PenalidadeID;
            recuperacaoCredito.ProcessoAIPenalidade = penalidade;
            recuperacaoCredito.ProcessoAISituacaoPenalidadeValorID = ESituacaoPenalidadeRecuperacaoCreditoProcessoAI.Manter_em_grau_mínimo;
            return recuperacaoCredito;
        }
    }
}