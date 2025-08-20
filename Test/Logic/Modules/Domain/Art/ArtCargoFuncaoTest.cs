namespace Test.Logic.Modules.Domain.Art
{
    using Builders.Financeiro;
    using global::Domain.Logic.Entities.Financeiro;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public class ArtCargoFuncaoTest
    {
        private readonly decimal _valorFaixa1CargoFuncao = new decimal(82.94);

        private const int Faixa1 = 1;

        [Test]
        public void Dada_Uma_Art_De_Cargo_Função_A_Posição_Da_Faixa_Deve_Ser_Faixa1()
        {
            var criterio = MontarCriterio();

            var faixaArt = criterio.ObterPosicaoFaixaCriterioCobrancaIDArtPeloValor(_valorFaixa1CargoFuncao);

            Assert.AreEqual(Faixa1, faixaArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Cargo_Função_Com_Valor_Do_Contrato_Menor_Ou_Igual_Á_8000_Reais_O_Valor_Do_Campo_FaixaCriterioCobrancaID_Deve_Ser_O_ID_Da_Faixa1()
        {
            var criterio = MontarCriterio();

            var faixaCriterioCobrancaIDArt = criterio.ObterFaixaCriterioCobrancaIDArtPeloValor(150000);

            Assert.AreEqual(null, faixaCriterioCobrancaIDArt);
        }

        private CriterioCobranca MontarCriterio()
        {
            return CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComAnoReferencia(Today.Year)
                .ComValor(_valorFaixa1CargoFuncao)
                .Criar();
        }
    }
}