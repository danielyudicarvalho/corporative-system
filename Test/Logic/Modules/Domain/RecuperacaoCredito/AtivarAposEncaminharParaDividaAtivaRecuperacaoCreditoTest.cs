namespace Test.Logic.Modules.Domain.RecuperacaoCredito
{
    using Builders.Financeiro.Boleto;
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class RecuperacaoCreditoTest
    {
        [Test]
        public void Dado_Verifica_Se_Pode_Ativar_Após_Encaminhar_Para_Dívida_Ativa_Em_Que_A_Recuperação_De_Crédito_Não_Esteja_Encaminhada_Para_Dívida_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaAtivarAposEncaminharParaDividaAtiva();
            recuperacaoCredito.SituacaoValorID = ESituacaoRecuperacaoCredito.ATIVA;

            recuperacaoCredito.VerificaSePodeAtivarAposEncaminharParaDividaAtiva();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Ativar_Após_Encaminhar_Para_Dívida_Ativa_Em_Que_A_Recuperação_De_Crédito_Possua_Boleto_Residual_Vencido_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaAtivarAposEncaminharParaDividaAtiva();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1)
                .ComDataVencimento(Today.AddDays(-1))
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

            recuperacaoCredito.VerificaSePodeAtivarAposEncaminharParaDividaAtiva();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Ativar_Após_Encaminhar_Para_Dívida_Ativa_Em_Que_A_Recuperação_De_Crédito_Valida_Para_Ativar_Após_Encaminhar_Para_Dívida_Ativa_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaAtivarAposEncaminharParaDividaAtiva();

            recuperacaoCredito.VerificaSePodeAtivarAposEncaminharParaDividaAtiva();

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Ativar_Após_Encaminhar_Para_Dívida_Ativa_Realizado_O_Campo_SituacaoValorID_Deve_Ser_Encaminhar_Para_Dívida_Ativa()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaAtivarAposEncaminharParaDividaAtiva();

            recuperacaoCredito.AtivarAposEncaminharParaDividaAtiva(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoRecuperacaoCredito.ATIVA, recuperacaoCredito.SituacaoValorID);
        }

        [Test]
        public void Dado_Ativar_Após_Encaminhar_Para_Dívida_Ativa_Realizado_A_Última_Situação_Da_Recuperação_De_Crédito_Deve_Ser_Encaminhar_Para_Dívida_Ativa()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaAtivarAposEncaminharParaDividaAtiva();

            recuperacaoCredito.AtivarAposEncaminharParaDividaAtiva(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoRecuperacaoCredito.ATIVA, recuperacaoCredito.Situacoes.Last().SituacaoValorID);
        }

        private RecuperacaoCredito RecuperacaoCreditoValidaParaAtivarAposEncaminharParaDividaAtiva()
        {
            return RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Dívida_Ativa)
                .Criar();
        }
    }
}