namespace Test.Logic.Modules.Domain.RecuperacaoCredito
{
    using static System.DateTime;
    using System.Linq;
    using NUnit.Framework;
    using global::Domain.Logic.ConstantTypes;
    using Test.Logic.Builders.RecuperacaoCredito;
    using global::Domain.Logic.Entities.RecuperacaoCredito;

    [TestFixture]
    public partial class RecuperacaoCreditoTest
    {
        [Test]
        public void Ao_Validar_Passo_3_E_Não_Tiver_Titulo_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaPasso3();
            recuperacaoCredito.TituloID = null;

            recuperacaoCredito.ValidarPasso3();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_3_E_O_Total_De_Parcelas_For_Diferente_Do_Total_De_Parcelas_Do_Titulo_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaPasso3();
            recuperacaoCredito.Titulo.TotalParcelas = 1;
            recuperacaoCredito.ValidarPasso3();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_3_E_Não_Tiver_Parcela_Ativa_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaPasso3();

            recuperacaoCredito.Parcelas.Clear();

            recuperacaoCredito.ValidarPasso3();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_3_E_Tiver_Juros_E_Não_Tiver_Porcentagem_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaPasso3();

            recuperacaoCredito.PorcentagemDescontoJuros = null;

            recuperacaoCredito.ValidarPasso3();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Validar_Passo_3_E_Estiver_Valida_Retornar_Sucesso()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaPasso3();

            recuperacaoCredito.ValidarPasso3();

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        private RecuperacaoCredito RecuperacaoCreditoValidaPasso3()
        {
            var parcela2 = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComDataVencimento(Today.AddDays(30))
                .ComNumeroParcela(2)
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .Criar();

            var parcela1 = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComDataVencimento(Today)
                .ComNumeroParcela(1)
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)

                .Criar();
            var recuperacaoCredito = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComTotalParcelas(1)
                .ComValorDevido(1000)
                .AdicionarParcela(parcela1)
                .AdicionarParcela(parcela2)
                .ComValorTotalJuros(50)
                .ComPorcentagemDescontoJuros(90)
                .ComTotalParcelas(2)
                .ComTituloID(5)
                .Criar();


            parcela1.RecuperacaoCredito = recuperacaoCredito;
            parcela1.RecuperacaoCreditoID = recuperacaoCredito.RecuperacaoCreditoID;
            parcela2.RecuperacaoCredito = recuperacaoCredito;
            parcela2.RecuperacaoCreditoID = recuperacaoCredito.RecuperacaoCreditoID;

            recuperacaoCredito.Titulo = TituloParcelado(2, recuperacaoCredito.ValorDevido.Value, recuperacaoCredito.ValorTotalJuros.Value);

            recuperacaoCredito.ParcelasAtivas.First(x => x.NumeroParcela == 1).Guias.ToList().AddRange(recuperacaoCredito.Titulo.ObterGuiasAtivasPorParcela(1).ToList());
            recuperacaoCredito.ParcelasAtivas.First(x => x.NumeroParcela == 2).Guias.ToList().AddRange(recuperacaoCredito.Titulo.ObterGuiasAtivasPorParcela(2).ToList());

            return recuperacaoCredito;

        }

    }
}
