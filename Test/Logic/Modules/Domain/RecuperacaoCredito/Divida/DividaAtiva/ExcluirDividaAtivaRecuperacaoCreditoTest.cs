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
        public void Dado_Excluir_Dívida_Ativa_Em_Que_A_Recuperação_De_Crédito_Não_Esteja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaExcluirDivida();
            recuperacaoCredito.SituacaoValorID = ESituacaoRecuperacaoCredito.CANCELADA;

            recuperacaoCredito.ExcluirDividaAtiva(1, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Excluir_Dívida_Ativa_Em_Que_O_Último_Passo_Da_Recuperação_De_Crédito_Não_Seja_Devedor_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaExcluirDivida();
            recuperacaoCredito.PassoValorID = EPassoRecuperacaoCredito.Passo_2________Dívida;

            recuperacaoCredito.ExcluirDividaAtiva(1, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Excluir_Dívida_Ativa_Em_Que_A_Dívida_Não_Exista_Na_Recuperação_De_Crédito_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaExcluirDivida();
            recuperacaoCredito.DividasAtivas.Clear();

            recuperacaoCredito.ExcluirDividaAtiva(1, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Excluir_Dívida_Ativa_Em_Que_A_Dívida_Já_Tenha_Sido_Excluída_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaExcluirDivida();
            recuperacaoCredito.DividasAtivas.Last().SituacaoValorID = ESituacaoRecuperacaoCreditoDividaAtiva.EXCLUÍDA;

            recuperacaoCredito.ExcluirDividaAtiva(recuperacaoCredito.DividasAtivas.Last().RecuperacaoCreditoDividaAtivaID, _usuarioLogado.UsuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Excluir_Dívida_Ativa_Realizado_A_Situação_Da_Última_Dívida_Ativa_Deve_Ser_Excluída()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaExcluirDivida();

            recuperacaoCredito.ExcluirDividaAtiva(recuperacaoCredito.DividasAtivas.Last().RecuperacaoCreditoDividaAtivaID, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoRecuperacaoCreditoDividaAtiva.EXCLUÍDA, recuperacaoCredito.DividasAtivas.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Excluir_Dívida_Ativa_Realizado_Os_Campos_UsuarioAtualizacaoID_E_DataAtualizacao_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaExcluirDivida();

            recuperacaoCredito.ExcluirDividaAtiva(recuperacaoCredito.DividasAtivas.Last().RecuperacaoCreditoDividaAtivaID, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.DividasAtivas.Last().UsuarioAtualizacaoID.HasValue);
            Assert.True(recuperacaoCredito.DividasAtivas.Last().DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, recuperacaoCredito.DividasAtivas.Last().UsuarioAtualizacaoID);
            Assert.AreEqual(Today, recuperacaoCredito.DividasAtivas.Last().DataAtualizacao.Value.Date);
        }

        private RecuperacaoCredito RecuperacaoCreditoValidaExcluirDivida()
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