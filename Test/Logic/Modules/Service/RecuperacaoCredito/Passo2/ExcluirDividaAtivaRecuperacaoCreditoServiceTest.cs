namespace Test.Logic.Modules.Service.RecuperacaoCredito.Passo2
{
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public partial class DividaRecuperacaoCreditoServiceTest
    {
        [Test]
        public void Dado_Excluir_Dívida_Ativa_Em_Que_A_Recuperação_De_Crédito_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Adicionar_Dívida_Ativa()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var recuperacaoCredito = _service.ExcluirDividaAtiva(1, 1, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Excluir_Dívida_Ativa_Realizado_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaCancelamentoDivida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);

            recuperacaoCredito = _service.ExcluirDividaAtiva(recuperacaoCredito.RecuperacaoCreditoID, recuperacaoCredito.DividasAtivasValidas.Last().RecuperacaoCreditoDividaAtivaID, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        private RecuperacaoCredito RecuperacaoCreditoValidaCancelamentoDivida()
        {
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoDividaAtivaBuilder
                .CriarUmaNovaRecuperacaoCreditoDividaAtiva()
                .ComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA)
                .ComRecuperacaoCreditoDividaAtivaID(Guid.NewGuid().GetHashCode())
                .Criar();
            var recuperacaoCredito = RecuperacaoCreditoValida();
            recuperacaoCredito.DividasAtivas.Add(recuperacaoCreditoDividaAtiva);
            return recuperacaoCredito;
        }
    }
}