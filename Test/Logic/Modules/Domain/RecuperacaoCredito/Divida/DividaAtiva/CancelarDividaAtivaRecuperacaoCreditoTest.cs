namespace Test.Logic.Modules.Domain.RecuperacaoCredito
{
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class RecuperacaoCreditoTest
    {
        [Test]
        public void Dado_Cancelar_Dívida_Ativa_Em_Que_A_Recuperação_De_Crédito_Não_Esteja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaCancelamentoDivida();
            recuperacaoCredito.SituacaoValorID = ESituacaoRecuperacaoCredito.CANCELADA;

            recuperacaoCredito.CancelarDividaAtiva(1, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Dívida_Ativa_Em_Que_O_Último_Passo_Da_Recuperação_De_Crédito_Não_Seja_Devedor_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaCancelamentoDivida();
            recuperacaoCredito.PassoValorID = EPassoRecuperacaoCredito.Passo_2________Dívida;

            recuperacaoCredito.CancelarDividaAtiva(1, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Dívida_Ativa_Em_Que_A_Dívida_Não_Exista_Na_Recuperação_De_Crédito_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaCancelamentoDivida();
            recuperacaoCredito.DividasAtivas.Clear();

            recuperacaoCredito.CancelarDividaAtiva(1, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Dívida_Ativa_Em_Que_A_Dívida_Já_Tenha_Sido_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaCancelamentoDivida();
            recuperacaoCredito.DividasAtivas.Last().SituacaoValorID = ESituacaoRecuperacaoCreditoDividaAtiva.CANCELADA;

            recuperacaoCredito.CancelarDividaAtiva(recuperacaoCredito.DividasAtivas.Last().RecuperacaoCreditoDividaAtivaID, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Dívida_Ativa_Realizado_A_Situação_Da_Última_Dívida_Ativa_Deve_Ser_Cancelada()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaCancelamentoDivida();

            recuperacaoCredito.CancelarDividaAtiva(recuperacaoCredito.DividasAtivas.Last().RecuperacaoCreditoDividaAtivaID, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoRecuperacaoCreditoDividaAtiva.CANCELADA, recuperacaoCredito.DividasAtivas.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Cancelar_Dívida_Ativa_Realizado_Os_Campos_UsuarioAtualizacaoID_E_DataAtualizacao_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaCancelamentoDivida();

            recuperacaoCredito.CancelarDividaAtiva(recuperacaoCredito.DividasAtivas.Last().RecuperacaoCreditoDividaAtivaID, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.DividasAtivas.Last().UsuarioAtualizacaoID.HasValue);
            Assert.True(recuperacaoCredito.DividasAtivas.Last().DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, recuperacaoCredito.DividasAtivas.Last().UsuarioAtualizacaoID);
            Assert.AreEqual(Today, recuperacaoCredito.DividasAtivas.Last().DataAtualizacao.Value.Date);
        }

        private RecuperacaoCredito RecuperacaoCreditoValidaCancelamentoDivida()
        {
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaBuilder
                .CriarUmaNovaRecuperacaoCreditoDividaAtiva()
                .ComRecuperacaoCreditoDividaAtivaID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA)
                .Criar();
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso2();
            recuperacaoCreditoDividaAtiva.RecuperacaoCredito = recuperacaoCredito;
            recuperacaoCreditoDividaAtiva.RecuperacaoCreditoID = recuperacaoCredito.RecuperacaoCreditoID;
            recuperacaoCredito.DividasAtivas.Add(recuperacaoCreditoDividaAtiva);
            return recuperacaoCredito;
        }
    }
}