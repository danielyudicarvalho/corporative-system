namespace Test.Logic.Modules.Service.RecuperacaoCredito.Passo2
{
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using Moq;
    using NUnit.Framework;
    using System;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaRecuperacaoCreditoServiceTest
    {
        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_A_Recuperação_De_Crédito_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Adicionar_Dívida_Ativa()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComDividaAtivaValidaPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            var recuperacaoCredito = _service.AdicionarDividaAtiva(RecuperacaoCreditoDividaAtivaTela(), _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Dívida_Ativa_Em_Que_A_Dívida_Ativa_Já_Esteja_Sendo_Utilizada_Em_Uma_Outra_Recuperação_De_Crédito_Por_Número_De_Processo_Não_Deve_Permitir_Adicionar_Dívida_Ativa()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(RecuperacaoCreditoValida());
            _repository.Setup(_ => _.ExisteRecuperacaoCreditoComDividaAtivaValidaPorNumeroProcesso(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            var recuperacaoCredito = _service.AdicionarDividaAtiva(RecuperacaoCreditoDividaAtivaTela(), _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        private RecuperacaoCreditoDividaAtiva RecuperacaoCreditoDividaAtivaTela()
        {
            return RecuperacaoCreditoDividaAtivaBuilder
                .CriarUmaNovaRecuperacaoCreditoDividaAtiva()
                .ComNumeroProcesso($"{Today.Year}{Guid.NewGuid().GetHashCode()}")
                .ComTipoProcessoDividaAtiva(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComValorInicialDevido(100)
                .ComValorAtualizado(150)
                .ComValorJurosMora(20)
                .ComFaseDividaAtiva(EFaseDividaAtiva.Administrativa)
                .ComTipoCobrancaDividaAtiva(ETipoCobrancaDividaAtivaRecuperacaoCredito.Carta_de_Cobrança)
                .Criar();
        }
    }
}