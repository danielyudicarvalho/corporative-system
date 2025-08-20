namespace Test.Logic.Modules.Domain.RecuperacaoCredito
{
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
        public void Dado_Verifica_Se_Pode_Encaminhar_Para_Dívida_Ativa_Em_Que_A_Recuperação_De_Crédito_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaEncaminharParaDividaAtiva();
            recuperacaoCredito.SituacaoValorID = ESituacaoRecuperacaoCredito.PENDENTE;

            recuperacaoCredito.VerificaSePodeEncaminharParaDividaAtiva();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Encaminhar_Para_Dívida_Ativa_Em_Que_A_Recuperação_De_Crédito_Não_Possua_Parcelamento_Vencido_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaEncaminharParaDividaAtiva();
            recuperacaoCredito.Parcelas.ToList().ForEach(p => p.DataVencimento = Today);

            recuperacaoCredito.VerificaSePodeEncaminharParaDividaAtiva();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Encaminhar_Para_Dívida_Ativa_Em_Que_A_Recuperação_De_Crédito_Possua_Parcelamento_Vencido_Com_Pagamento_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaEncaminharParaDividaAtiva();
            recuperacaoCredito.Parcelas.ToList().ForEach(p =>
            {
                p.ValorPago = p.Valor;
                p.DataPagamento = Today;
            });

            recuperacaoCredito.VerificaSePodeEncaminharParaDividaAtiva();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Encaminhar_Para_Dívida_Ativa_Em_Que_A_Recuperação_De_Crédito_Esteja_Valida_Para_Encaminhar_Para_Dívida_Ativa_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaEncaminharParaDividaAtiva();

            recuperacaoCredito.VerificaSePodeEncaminharParaDividaAtiva();

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Encaminhar_Para_Dívida_Ativa_Realizado_O_Campo_SituacaoValorID_Deve_Ser_Encaminhar_Para_Dívida_Ativa()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaEncaminharParaDividaAtiva();

            recuperacaoCredito.EncaminharParaDividaAtiva(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoRecuperacaoCredito.ENCAMINHAR_PARA_DÍVIDA_ATIVA, recuperacaoCredito.SituacaoValorID);
        }

        [Test]
        public void Dado_Encaminhar_Para_Dívida_Ativa_Realizado_A_Última_Situação_Da_Recuperação_De_Crédito_Deve_Ser_Encaminhar_Para_Dívida_Ativa()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaEncaminharParaDividaAtiva();

            recuperacaoCredito.EncaminharParaDividaAtiva(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoRecuperacaoCredito.ENCAMINHAR_PARA_DÍVIDA_ATIVA, recuperacaoCredito.Situacoes.Last().SituacaoValorID);
        }

        private RecuperacaoCredito RecuperacaoCreditoValidaParaEncaminharParaDividaAtiva()
        {
            var recuperacaoParcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddMonths(-2))
                .ComNumeroParcela(1)
                .ComRecuperacaoCreditoParcelaID(1)
                .ComValor(150)
                .Criar();
            return RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Dívida_Ativa)
                .AdicionarParcela(recuperacaoParcela)
                .Criar();
        }
    }
}