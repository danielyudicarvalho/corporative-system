namespace Test.Logic.Modules.Service.Financeiro.Boleto
{
    using Builders.Art;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GerarSegundaViaBoletoServiceTest
    {
        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_E_De_Art_E_Não_E_A_Posteriori_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(1)
                .ComTipoArt(ETipoArt.CARGO__FUNÇÃO)
                .Criar();
            var boleto = BoletoValidoParaSegundaVia();
            boleto.Guias.First().Titulo.Arts.Add(art);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.False(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_E_De_Art_E_For_A_Posteriori_Deve_Gerar_2ª_Via()
        {
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(1)
                .ComTipoArt(ETipoArt.CARGO__FUNÇÃO)
                .Aposteriori()
                .Criar();
            var boleto = BoletoValidoParaSegundaVia();
            boleto.Guias.First().Titulo.Arts.Add(art);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.True(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }
    }
}