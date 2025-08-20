namespace Test.Logic.Modules.Domain.Diaria.DeslocamentoTerrestre
{
    using global::Domain.Logic.ConstantTypes;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaDeslocamentoTerrestreTest
    {
        [Test]
        public void Dado_Ativar_Em_Que_O_Deslocamento_Terrestre_Não_Esteja_Cancelado_Deve_Retornar_Quebra_De_Regra()
        {
            var deslocamentoTerrestre = DeslocamentoTerrestreValido();

            deslocamentoTerrestre.Ativar(_usuarioLogado.UsuarioID);

            Assert.False(deslocamentoTerrestre.EhValido, deslocamentoTerrestre.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Ativar_Deslocamento_Terrestre_Realizado_A_Situação_Deve_Ser_Ativo()
        {
            var deslocamentoTerrestre = DeslocamentoTerrestreValido();
            deslocamentoTerrestre.SituacaoValorID = ESituacaoDiariaDeslocamentoTerrestre.CANCELADO;

            deslocamentoTerrestre.Ativar(_usuarioLogado.UsuarioID);

            Assert.True(deslocamentoTerrestre.EhValido, deslocamentoTerrestre.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaDeslocamentoTerrestre.ATIVO, deslocamentoTerrestre.SituacaoValorID);
        }

        [Test]
        public void Dado_Ativar_Deslocamento_Terrestre_Realizado_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var deslocamentoTerrestre = DeslocamentoTerrestreValido();
            deslocamentoTerrestre.SituacaoValorID = ESituacaoDiariaDeslocamentoTerrestre.CANCELADO;

            deslocamentoTerrestre.Ativar(_usuarioLogado.UsuarioID);

            Assert.True(deslocamentoTerrestre.EhValido, deslocamentoTerrestre.ObterMensagensPorExtenso());
            Assert.True(deslocamentoTerrestre.DataAtualizacao.HasValue);
            Assert.True(deslocamentoTerrestre.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, deslocamentoTerrestre.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, deslocamentoTerrestre.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Cancelar_Em_Que_O_Deslocamento_Terrestre_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var deslocamentoTerrestre = DeslocamentoTerrestreValido();
            deslocamentoTerrestre.SituacaoValorID = ESituacaoDiariaDeslocamentoTerrestre.CANCELADO;

            deslocamentoTerrestre.Cancelar(_usuarioLogado.UsuarioID);

            Assert.False(deslocamentoTerrestre.EhValido, deslocamentoTerrestre.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Deslocamento_Terrestre_Realizado_A_Situação_Deve_Ser_Cancelado()
        {
            var deslocamentoTerrestre = DeslocamentoTerrestreValido();

            deslocamentoTerrestre.Cancelar(_usuarioLogado.UsuarioID);

            Assert.True(deslocamentoTerrestre.EhValido, deslocamentoTerrestre.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaDeslocamentoTerrestre.CANCELADO, deslocamentoTerrestre.SituacaoValorID);
        }

        [Test]
        public void Dado_Cancelar_Deslocamento_Terrestre_Realizado_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var deslocamentoTerrestre = DeslocamentoTerrestreValido();

            deslocamentoTerrestre.Cancelar(_usuarioLogado.UsuarioID);

            Assert.True(deslocamentoTerrestre.EhValido, deslocamentoTerrestre.ObterMensagensPorExtenso());
            Assert.True(deslocamentoTerrestre.DataAtualizacao.HasValue);
            Assert.True(deslocamentoTerrestre.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, deslocamentoTerrestre.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, deslocamentoTerrestre.UsuarioAtualizacaoID);
        }
    }
}