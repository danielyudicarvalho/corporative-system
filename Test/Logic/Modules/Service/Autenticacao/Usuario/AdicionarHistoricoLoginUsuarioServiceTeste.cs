namespace Test.Logic.Modules.Service.Autenticacao.Usuario
{
    using Builders.Autenticacao.Usuario;
    using global::Domain.Logic.Entities.Autenticacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class UsuarioServiceTest
    {
        [Test]
        public void Dado_Adicionar_Histórico_Login_Em_Que_O_Usuário_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var usuario = _service.AdicionarHistoricoLogin(HistoricoLoginValido());

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Histórico_Login_Realizado_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);

            usuario = _service.AdicionarHistoricoLogin(HistoricoLoginValido());

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Histórico_Login_Realizado_O_Usuário_Deve_Possuir_Histórico_De_Login()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuario);

            usuario = _service.AdicionarHistoricoLogin(HistoricoLoginValido());

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
            Assert.True(usuario.HistoricosLogins.Any());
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