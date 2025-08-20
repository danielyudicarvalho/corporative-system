namespace Test.Logic.Modules.Domain.Diaria.Autorizador
{
    using global::Domain.Logic.ConstantTypes;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaAutorizadorTest
    {
        [Test]
        public void Dado_Cancelar_Em_Que_O_Autorizador_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var autorizador = AutorizadorValida();
            autorizador.SituacaoValorID = ESituacaoDiariaAutorizador.CANCELADO;

            autorizador.Cancelar(_usuarioLogado.UsuarioID);

            Assert.False(autorizador.EhValido, autorizador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Autorizador_Em_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var autorizador = AutorizadorValida();

            autorizador.Cancelar(_usuarioLogado.UsuarioID);

            Assert.True(autorizador.EhValido, autorizador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Autorizador_Realizado_A_Situação_Deve_Ser_Cancelado()
        {
            var autorizador = AutorizadorValida();

            autorizador.Cancelar(_usuarioLogado.UsuarioID);

            Assert.True(autorizador.EhValido, autorizador.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaAutorizador.CANCELADO, autorizador.SituacaoValorID);
        }

        [Test]
        public void Dado_Cancelar_Autorizador_Realizado_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var autorizador = AutorizadorValida();

            autorizador.Cancelar(_usuarioLogado.UsuarioID);

            Assert.True(autorizador.EhValido, autorizador.ObterMensagensPorExtenso());
            Assert.True(autorizador.DataAtualizacao.HasValue);
            Assert.True(autorizador.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, autorizador.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, autorizador.UsuarioAtualizacaoID);
        }
    }
}