namespace Test.Logic.Modules.Domain.DividaAtiva
{
    using Builders.DividaAtiva;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using NUnit.Framework;
    using System;

    [TestFixture]
    public class DividaAtivaTCRescindidoParcelaTest
    {
        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Não_Possuir_Valor_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaValida();
            parcela.Valor = 0;
            Assert.False(parcela.EstadoValido(),parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Não_Possuir_Numero_Da_Parcela_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaValida();
            parcela.NumeroParcela = 0;
            Assert.False(parcela.EstadoValido(), parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Não_Possuir_Data_De_Vencimento_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaValida();
            parcela.DataVencimento = DateTime.MinValue;
            Assert.False(parcela.EstadoValido(), parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Não_Possuir_SituaçãoValorID_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaValida();
            parcela.SituacaoValorID = 0;
            Assert.False(parcela.EstadoValido(), parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Não_Possuir_Usuario_DE_CadastroID_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaValida();
            parcela.UsuarioCadastroID = 0;
            Assert.False(parcela.EstadoValido(), parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Não_Possuir_Data_De_Cadastro_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaValida();
            parcela.DataCadastro = DateTime.MinValue;
            Assert.False(parcela.EstadoValido(), parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_Que_Satisfaca_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var parcela = ParcelaValida();
        
            Assert.True(parcela.EstadoValido(), parcela.ObterMensagensPorExtenso());
        }
        private DividaAtivaParcelaRescindida ParcelaValida()
        {

          return DividaAtivaParcelaRescindidaBuilder.CriarUmaNovaDividaAtivaTcRescindidoParcela()
                .ComNumeroParcela(1)
                .ComDataCadastro(DateTime.Now)
                .ComUsuarioCadastroID(5)
                .ComSituacaoValorID(ESituacaoDividaAtivaParcelaRescindida.ATIVO)
                .ComValor(5)
                .ComDataVencimento(DateTime.Today.AddDays(-1))
                .Criar();

        }

    }
}
