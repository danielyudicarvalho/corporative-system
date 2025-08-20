namespace Test.Logic.Modules.Domain.Art
{
    using NUnit.Framework;
    using global::Domain.Logic.Entities.Financeiro;
    using Builders.Financeiro;
    using static System.DateTime;

    [TestFixture]
    public class ArtMultiplaMensalTest
    {
        private readonly decimal _valorFaixa1MultiplaMensal = new decimal(1.61);
        private readonly decimal _valorFaixa2MultiplaMensal = new decimal(3.27);
        private readonly decimal _valorFaixa3MultiplaMensal = new decimal(4.87);
        private readonly decimal _valorFaixa4MultiplaMensal = new decimal(8.16);
        private readonly decimal _valorFaixa5MultiplaMensal = new decimal(13.12);
        private readonly decimal _valorFaixa6MultiplaMensal = new decimal(19.67);
        private readonly decimal _valorFaixa7MultiplaMensal = new decimal(26.39);
        private readonly decimal _valorFaixa8MultiplaMensal = new decimal(82.94);
        private readonly decimal _valorFaixa9MultiplaMensal = new decimal(145.15);
        private readonly decimal _valorFaixa10MultiplaMensal = new decimal(218.54);

        private const int Faixa1 = 1;
        private const int Faixa2 = 2;
        private const int Faixa3 = 3;
        private const int Faixa4 = 4;
        private const int Faixa5 = 5;
        private const int Faixa6 = 6;
        private const int Faixa7 = 7;
        private const int Faixa8 = 8;
        private const int Faixa9 = 9;
        private const int Faixa10 = 10;

        [Test]
        public void Dada_Uma_Art_De_Multipla_Mensal_Com_Valor_Do_Contrato_Menor_Ou_Igual_Á_200_Reais_A_Posição_Da_Faixa_Deve_Ser_Faixa1()
        {
            var criterio = MontarCriterio();

            var faixaArt = criterio.ObterPosicaoFaixaCriterioCobrancaIDArtPeloValor(_valorFaixa1MultiplaMensal);

            Assert.AreEqual(Faixa1, faixaArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Multipla_Mensal_Com_Valor_Do_Contrato_Maior_Que_200_Reais_E_Menor_Ou_Igual_Á_300_Reais_A_Posição_Da_Faixa_Deve_Ser_Faixa2()
        {
            var criterio = MontarCriterio();

            var faixaArt = criterio.ObterPosicaoFaixaCriterioCobrancaIDArtPeloValor(_valorFaixa2MultiplaMensal);

            Assert.AreEqual(Faixa2, faixaArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Multipla_Mensal_Com_Valor_Do_Contrato_Maior_Que_300_Reais_E_Menor_Ou_Igual_Á_500_Reais_A_Posição_Da_Faixa_Deve_Ser_Faixa3()
        {
            var criterio = MontarCriterio();

            var faixaArt = criterio.ObterPosicaoFaixaCriterioCobrancaIDArtPeloValor(_valorFaixa3MultiplaMensal);

            Assert.AreEqual(Faixa3, faixaArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Multipla_Mensal_Com_Valor_Do_Contrato_Maior_Que_500_Reais_E_Menor_Ou_Igual_Á_1000_Reais_A_Posição_Da_Faixa_Deve_Ser_Faixa4()
        {
            var criterio = MontarCriterio();

            var faixaArt = criterio.ObterPosicaoFaixaCriterioCobrancaIDArtPeloValor(_valorFaixa4MultiplaMensal);

            Assert.AreEqual(Faixa4, faixaArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Multipla_Mensal_Com_Valor_Do_Contrato_Maior_Que_1000_Reais_E_Menor_Ou_Igual_Á_2000_Reais_A_Posição_Da_Faixa_Deve_Ser_Faixa5()
        {
            var criterio = MontarCriterio();

            var faixaArt = criterio.ObterPosicaoFaixaCriterioCobrancaIDArtPeloValor(_valorFaixa5MultiplaMensal);

            Assert.AreEqual(Faixa5, faixaArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Multipla_Mensal_Com_Valor_Do_Contrato_Maior_Que_2000_Reais_E_Menor_Ou_Igual_Á_3000_Reais_A_Posição_Da_Faixa_Deve_Ser_Faixa6()
        {
            var criterio = MontarCriterio();

            var faixaArt = criterio.ObterPosicaoFaixaCriterioCobrancaIDArtPeloValor(_valorFaixa6MultiplaMensal);

            Assert.AreEqual(Faixa6, faixaArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Multipla_Mensal_Com_Valor_Do_Contrato_Maior_Que_3000_Reais_E_Menor_Ou_Igual_Á_4000_Reais_A_Posição_Da_Faixa_Deve_Ser_Faixa7()
        {
            var criterio = MontarCriterio();

            var faixaArt = criterio.ObterPosicaoFaixaCriterioCobrancaIDArtPeloValor(_valorFaixa7MultiplaMensal);

            Assert.AreEqual(Faixa7, faixaArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Multipla_Mensal_Com_Valor_Do_Contrato_Maior_Que_4000_Reais_E_Menor_Ou_Igual_Á_8000_Reais_A_Posição_Da_Faixa_Deve_Ser_Faixa8()
        {
            var criterio = MontarCriterio();

            var faixaArt = criterio.ObterPosicaoFaixaCriterioCobrancaIDArtPeloValor(_valorFaixa8MultiplaMensal);

            Assert.AreEqual(Faixa8, faixaArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Multipla_Mensal_Com_Valor_Do_Contrato_Maior_Que_8000_Reais_E_Menor_Ou_Igual_Á_15000_Reais_A_Posição_Da_Faixa_Deve_Ser_Faixa9()
        {
            var criterio = MontarCriterio();

            var faixaArt = criterio.ObterPosicaoFaixaCriterioCobrancaIDArtPeloValor(_valorFaixa9MultiplaMensal);

            Assert.AreEqual(Faixa9, faixaArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Multipla_Mensal_Com_Valor_Do_Contrato_Maior_Que_15000_Reais_A_Posição_Da_Faixa_Deve_Ser_Faixa10()
        {
            var criterio = MontarCriterio();

            var faixaArt = criterio.ObterPosicaoFaixaCriterioCobrancaIDArtPeloValor(_valorFaixa10MultiplaMensal);

            Assert.AreEqual(Faixa10, faixaArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Multipla_Mensal_Com_Valor_Do_Contrato_Menor_Ou_Igual_Á_200_Reais_O_Valor_Do_Campo_FaixaCriterioCobrancaID_Deve_Ser_O_ID_Da_Faixa1()
        {
            var valor = new decimal(200);
            var criterio = MontarCriterio();
            var faixaCriterio = criterio.ObterFaixaPeloIntervalo(valor);

            var faixaCriterioCobrancaIDArt = criterio.ObterFaixaCriterioCobrancaIDArtPeloValor(valor);

            Assert.AreEqual(faixaCriterio.FaixaCriterioCobrancaID, faixaCriterioCobrancaIDArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Multipla_Mensal_Com_Valor_Do_Contrato_Maior_Que_200_Reais_E_Menor_Ou_Igual_Á_300_Reais_O_Valor_Do_Campo_FaixaCriterioCobrancaID_Deve_Ser_O_ID_Da_Faixa2()
        {
            var valor = new decimal(250);
            var criterio = MontarCriterio();
            var faixaCriterio = criterio.ObterFaixaPeloIntervalo(valor);

            var faixaCriterioCobrancaIDArt = criterio.ObterFaixaCriterioCobrancaIDArtPeloValor(valor);

            Assert.AreEqual(faixaCriterio.FaixaCriterioCobrancaID, faixaCriterioCobrancaIDArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Multipla_Mensal_Com_Valor_Do_Contrato_Maior_Que_300_Reais_E_Menor_Ou_Igual_Á_500_Reais_O_Valor_Do_Campo_FaixaCriterioCobrancaID_Deve_Ser_O_ID_Da_Faixa3()
        {
            var valor = new decimal(400);
            var criterio = MontarCriterio();
            var faixaCriterio = criterio.ObterFaixaPeloIntervalo(valor);

            var faixaCriterioCobrancaIDArt = criterio.ObterFaixaCriterioCobrancaIDArtPeloValor(valor);

            Assert.AreEqual(faixaCriterio.FaixaCriterioCobrancaID, faixaCriterioCobrancaIDArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Multipla_Mensal_Com_Valor_Do_Contrato_Maior_Que_500_Reais_E_Menor_Ou_Igual_Á_1000_Reais_O_Valor_Do_Campo_FaixaCriterioCobrancaID_Deve_Ser_O_ID_Da_Faixa4()
        {
            var valor = new decimal(600);
            var criterio = MontarCriterio();
            var faixaCriterio = criterio.ObterFaixaPeloIntervalo(valor);

            var faixaCriterioCobrancaIDArt = criterio.ObterFaixaCriterioCobrancaIDArtPeloValor(valor);

            Assert.AreEqual(faixaCriterio.FaixaCriterioCobrancaID, faixaCriterioCobrancaIDArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Multipla_Mensal_Com_Valor_Do_Contrato_Maior_Que_1000_Reais_E_Menor_Ou_Igual_Á_2000_Reais_O_Valor_Do_Campo_FaixaCriterioCobrancaID_Deve_Ser_O_ID_Da_Faixa5()
        {
            var valor = new decimal(1500);
            var criterio = MontarCriterio();
            var faixaCriterio = criterio.ObterFaixaPeloIntervalo(valor);

            var faixaCriterioCobrancaIDArt = criterio.ObterFaixaCriterioCobrancaIDArtPeloValor(valor);

            Assert.AreEqual(faixaCriterio.FaixaCriterioCobrancaID, faixaCriterioCobrancaIDArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Multipla_Mensal_Com_Valor_Do_Contrato_Maior_Que_2000_Reais_E_Menor_Ou_Igual_Á_3000_Reais_O_Valor_Do_Campo_FaixaCriterioCobrancaID_Deve_Ser_O_ID_Da_Faixa6()
        {
            var valor = new decimal(3000);
            var criterio = MontarCriterio();
            var faixaCriterio = criterio.ObterFaixaPeloIntervalo(valor);

            var faixaCriterioCobrancaIDArt = criterio.ObterFaixaCriterioCobrancaIDArtPeloValor(valor);

            Assert.AreEqual(faixaCriterio.FaixaCriterioCobrancaID, faixaCriterioCobrancaIDArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Multipla_Mensal_Com_Valor_Do_Contrato_Maior_Que_3000_Reais_E_Menor_Ou_Igual_Á_4000_Reais_O_Valor_Do_Campo_FaixaCriterioCobrancaID_Deve_Ser_O_ID_Da_Faixa7()
        {
            var valor = new decimal(3500);
            var criterio = MontarCriterio();
            var faixaCriterio = criterio.ObterFaixaPeloIntervalo(valor);

            var faixaCriterioCobrancaIDArt = criterio.ObterFaixaCriterioCobrancaIDArtPeloValor(valor);

            Assert.AreEqual(faixaCriterio.FaixaCriterioCobrancaID, faixaCriterioCobrancaIDArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Multipla_Mensal_Com_Valor_Do_Contrato_Maior_Que_4000_Reais_E_Menor_Ou_Igual_Á_8000_Reais_O_Valor_Do_Campo_FaixaCriterioCobrancaID_Deve_Ser_O_ID_Da_Faixa8()
        {
            var valor = new decimal(8000);
            var criterio = MontarCriterio();
            var faixaCriterio = criterio.ObterFaixaPeloIntervalo(valor);

            var faixaCriterioCobrancaIDArt = criterio.ObterFaixaCriterioCobrancaIDArtPeloValor(valor);

            Assert.AreEqual(faixaCriterio.FaixaCriterioCobrancaID, faixaCriterioCobrancaIDArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Multipla_Mensal_Com_Valor_Do_Contrato_Maior_Que_8000_Reais_E_Menor_Ou_Igual_Á_1500_Reais_O_Valor_Do_Campo_FaixaCriterioCobrancaID_Deve_Ser_O_ID_Da_Faixa9()
        {
            var valor = new decimal(9000);
            var criterio = MontarCriterio();
            var faixaCriterio = criterio.ObterFaixaPeloIntervalo(valor);

            var faixaCriterioCobrancaIDArt = criterio.ObterFaixaCriterioCobrancaIDArtPeloValor(valor);

            Assert.AreEqual(faixaCriterio.FaixaCriterioCobrancaID, faixaCriterioCobrancaIDArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Multipla_Mensal_Com_Valor_Do_Contrato_Maior_Que_15000_Reais_O_Valor_Do_Campo_FaixaCriterioCobrancaID_Deve_Ser_O_ID_Da_Faixa10()
        {
            var valor = new decimal(16000);
            var criterio = MontarCriterio();
            var faixaCriterio = criterio.ObterFaixaPeloIntervalo(valor);

            var faixaCriterioCobrancaIDArt = criterio.ObterFaixaCriterioCobrancaIDArtPeloValor(valor);

            Assert.AreEqual(faixaCriterio.FaixaCriterioCobrancaID, faixaCriterioCobrancaIDArt);
        }

        private CriterioCobranca MontarCriterio()
        {
            return CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComFaixasParaArtMultiplaMensal(Today.Year, _valorFaixa1MultiplaMensal, _valorFaixa2MultiplaMensal, _valorFaixa3MultiplaMensal, _valorFaixa4MultiplaMensal, _valorFaixa5MultiplaMensal, _valorFaixa6MultiplaMensal, _valorFaixa7MultiplaMensal, _valorFaixa8MultiplaMensal, _valorFaixa9MultiplaMensal, _valorFaixa10MultiplaMensal)
                .ComAnoReferencia(Today.Year)
                .Criar();
        }
    }
}