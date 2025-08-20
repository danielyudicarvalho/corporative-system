namespace Test.Logic.Modules.Service.Diaria.DeslocamentoTerrestre
{
    using Builders.Diaria;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Diaria.DeslocamentoTerrestre;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    public partial class DiariaDeslocamentoTerrestreServiceTest
    {
        [Test]
        public void Dado_Ativar_Deslocamento_Terrestre_Em_Que_A_Deslocamento_Terrestre_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _repository.Setup(_ => _.ExisteDeslocamentoTerrestreAtivo(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var deslocamentoTerrestre = _service.Ativar(1, _usuarioLogado);

            Assert.False(deslocamentoTerrestre.EhValido, deslocamentoTerrestre.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Ativar_Deslocamento_Terrestre_Em_Que_Ja_Possua_Outro_Deslocamento_Terrestre_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var deslocamentoTerrestre = DeslocamentoTerrestreValido();
            deslocamentoTerrestre.SituacaoValorID = ESituacaoDiariaDeslocamentoTerrestre.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(deslocamentoTerrestre);
            _repository.Setup(_ => _.ExisteDeslocamentoTerrestreAtivo(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            deslocamentoTerrestre = _service.Ativar(deslocamentoTerrestre.DiariaDeslocamentoTerrestreID, _usuarioLogado);

            Assert.False(deslocamentoTerrestre.EhValido, deslocamentoTerrestre.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Ativar_Deslocamento_Terrestre_Realizado_A_Situação_Deve_Ser_Ativa()
        {
            var deslocamentoTerrestre = DeslocamentoTerrestreValido();
            deslocamentoTerrestre.SituacaoValorID = ESituacaoDiariaDeslocamentoTerrestre.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(deslocamentoTerrestre);
            _repository.Setup(_ => _.ExisteDeslocamentoTerrestreAtivo(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            deslocamentoTerrestre = _service.Ativar(deslocamentoTerrestre.DiariaDeslocamentoTerrestreID, _usuarioLogado);

            Assert.True(deslocamentoTerrestre.EhValido, deslocamentoTerrestre.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaDeslocamentoTerrestre.ATIVO, deslocamentoTerrestre.SituacaoValorID);
        }

        [Test]
        public void Dado_Cancelar_De_Aprovação_Em_Que_A_Deslocamento_Terrestre_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var deslocamentoTerrestre = _service.Cancelar(1, _usuarioLogado);

            Assert.False(deslocamentoTerrestre.EhValido, deslocamentoTerrestre.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Deslocamento_Terrestre_Realizado_A_Situação_Deve_Ser_Cancelada()
        {
            var deslocamentoTerrestre = DeslocamentoTerrestreValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(deslocamentoTerrestre);

            deslocamentoTerrestre = _service.Cancelar(deslocamentoTerrestre.DiariaDeslocamentoTerrestreID, _usuarioLogado);

            Assert.True(deslocamentoTerrestre.EhValido, deslocamentoTerrestre.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaDeslocamentoTerrestre.CANCELADO, deslocamentoTerrestre.SituacaoValorID);
        }

        private DiariaDeslocamentoTerrestre DeslocamentoTerrestreValido()
        {
            return DiariaDeslocamentoTerrestreBuilder
                .CriarUmaNovaDiariaDeslocamentoTerrestre()
                .ComMunicipioDestinoID(2)
                .ComMunicipioOrigemID(1)
                .ComQuilometro(100)
                .ComSituacao(ESituacaoDiariaDeslocamentoTerrestre.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
        }
    }
}