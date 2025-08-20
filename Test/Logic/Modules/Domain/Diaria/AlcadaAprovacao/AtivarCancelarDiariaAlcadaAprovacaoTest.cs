namespace Test.Logic.Modules.Domain.Diaria.AlcadaAprovacao
{
    using global::Domain.Logic.ConstantTypes;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaAlcadaAprovacaoTest
    {
        [Test]
        public void Dado_Ativar_Em_Que_A_Alçada_De_Aprovação_Não_Esteja_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();

            alcadaAprovacao.Ativar(_usuarioLogado.UsuarioID);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Ativar_Alçada_De_Aprovação_Realizado_A_Situação_Deve_Ser_Ativa()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            alcadaAprovacao.SituacaoValorID = ESituacaoDiariaAlcadaAprovacao.CANCELADA;

            alcadaAprovacao.Ativar(_usuarioLogado.UsuarioID);

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaAlcadaAprovacao.ATIVA, alcadaAprovacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Ativar_Alçada_De_Aprovação_Realizado_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            alcadaAprovacao.SituacaoValorID = ESituacaoDiariaAlcadaAprovacao.CANCELADA;

            alcadaAprovacao.Ativar(_usuarioLogado.UsuarioID);

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
            Assert.True(alcadaAprovacao.DataAtualizacao.HasValue);
            Assert.True(alcadaAprovacao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, alcadaAprovacao.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, alcadaAprovacao.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Cancelar_Em_Que_A_Alçada_De_Aprovação_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();
            alcadaAprovacao.SituacaoValorID = ESituacaoDiariaAlcadaAprovacao.CANCELADA;

            alcadaAprovacao.Cancelar(_usuarioLogado.UsuarioID);

            Assert.False(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Alçada_De_Aprovação_Realizado_A_Situação_Deve_Ser_Cancelada()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();

            alcadaAprovacao.Cancelar(_usuarioLogado.UsuarioID);

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaAlcadaAprovacao.CANCELADA, alcadaAprovacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Cancelar_Alçada_De_Aprovação_Realizado_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var alcadaAprovacao = AlcadaAprovacaoValida();

            alcadaAprovacao.Cancelar(_usuarioLogado.UsuarioID);

            Assert.True(alcadaAprovacao.EhValido, alcadaAprovacao.ObterMensagensPorExtenso());
            Assert.True(alcadaAprovacao.DataAtualizacao.HasValue);
            Assert.True(alcadaAprovacao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, alcadaAprovacao.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, alcadaAprovacao.UsuarioAtualizacaoID);
        }
    }
}