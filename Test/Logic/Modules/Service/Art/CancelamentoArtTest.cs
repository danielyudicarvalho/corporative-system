namespace Test.Logic.Modules.Service.Art
{
    using Builders.Art;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class ArtTest
    {
        [Test]
        public void Dada_Uma_Art_Com_A_Situação_Diferente_De_Ativa_Não_Deve_Realizar_O_Cancelamento()
        {
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComSituacao(ESituacaoART.BAIXADA)
                .ComMotivoCancelamento(EMotivosCancelamentoART.Nenhuma_das_atividades_técnicas_descritas_na_ART_foram_executadas)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = _service.Cancelar(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Art_Sem_Motivo_De_Cancelamento_Não_Deve_Realizar_O_Cancelamento()
        {
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComSituacao(ESituacaoART.ATIVA)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = _service.Cancelar(art, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelamento_Realizado_A_Art_Deve_Estar_Com_A_Situação_De_Cancelada()
        {
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComSituacao(ESituacaoART.ATIVA)
                .ComMotivoCancelamento(EMotivosCancelamentoART.Nenhuma_das_atividades_técnicas_descritas_na_ART_foram_executadas)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = _service.Cancelar(art, _usuarioLogado);

            Assert.AreEqual(art.SituacaoValorID, ESituacaoART.CANCELADA);
        }

        [Test]
        public void Dado_Cancelamento_Realizado_A_Art_Deve_Conter_Motivo_Do_Cancelamento()
        {
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComSituacao(ESituacaoART.ATIVA)
                .ComMotivoCancelamento(EMotivosCancelamentoART.Nenhuma_das_atividades_técnicas_descritas_na_ART_foram_executadas)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = _service.Cancelar(art, _usuarioLogado);

            Assert.True(art.MotivoCancelamentoValorID.HasValue);
        }

        [Test]
        public void Dado_Cancelamento_Realizado_A_Art_Deve_Conter_A_Data_Do_Cancelamento()
        {
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComSituacao(ESituacaoART.ATIVA)
                .ComMotivoCancelamento(EMotivosCancelamentoART.Nenhuma_das_atividades_técnicas_descritas_na_ART_foram_executadas)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = _service.Cancelar(art, _usuarioLogado);

            Assert.True(art.DataCancelamento.HasValue);
        }

        [Test]
        public void Dado_Cancelamento_Realizado_A_Art_Deve_Conter_A_Data_Do_Cancelamento_Válida()
        {
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComSituacao(ESituacaoART.ATIVA)
                .ComMotivoCancelamento(EMotivosCancelamentoART.Nenhuma_das_atividades_técnicas_descritas_na_ART_foram_executadas)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = _service.Cancelar(art, _usuarioLogado);

            Assert.True(art.DataCancelamento.HasValue);
            Assert.AreEqual(art.DataCancelamento.Value.Date, Today);
        }

        [Test]
        public void Dado_Cancelamento_Realizado_A_Art_Deve_Conter_O_Usuario_Do_Cancelamento()
        {
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComSituacao(ESituacaoART.ATIVA)
                .ComMotivoCancelamento(EMotivosCancelamentoART.Nenhuma_das_atividades_técnicas_descritas_na_ART_foram_executadas)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = _service.Cancelar(art, _usuarioLogado);

            Assert.True(art.UsuarioCancelamentoID.HasValue);
        }
    }
}