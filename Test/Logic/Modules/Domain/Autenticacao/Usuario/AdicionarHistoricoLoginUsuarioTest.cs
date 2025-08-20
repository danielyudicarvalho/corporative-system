namespace Test.Logic.Modules.Domain.Autenticacao.Usuario
{
    using Builders.Autenticacao.Usuario;
    using global::Domain.Logic.Entities.Autenticacao;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class UsuarioTest
    {
        [Test]
        public void Dado_Adicionar_Histórico_Login_Em_Que_O_Grupo_Acesso_Perfil_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .Criar();
            var historicoLogin = HistoricoLoginValido();
            historicoLogin.GrupoAcessoPerfilID = 0;

            usuario.AdicionarHistoricoLogin(historicoLogin);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Histórico_Login_Realizado_O_Usuário_Deve_Possuir_Histórico_De_Login()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .Criar();
            var historicoLogin = HistoricoLoginValido();

            usuario.AdicionarHistoricoLogin(historicoLogin);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
            Assert.True(usuario.HistoricosLogins.Any());
        }

        [Test]
        public void Dado_Adicionar_Histórico_Login_Realizado_A_Data_De_Login_Deve_Ser_A_Data_Atual()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .Criar();
            var historicoLogin = HistoricoLoginValido();

            usuario.AdicionarHistoricoLogin(historicoLogin);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
            Assert.AreEqual(Now.ToString("dd/MM/yyyy HH:mm"), usuario.HistoricosLogins.Last().DataLogin.ToString("dd/MM/yyyy HH:mm"));
        }

        private UsuarioHistoricoLogin HistoricoLoginValido()
        {
            return UsuarioHistoricoLoginBuilder
                .CriarUmNovoUsuarioHistoricoLogin()
                .ComDataLogin(Now)
                .ComGrupoAcessoPerfilID(1)
                .Criar();
        }
    }
}