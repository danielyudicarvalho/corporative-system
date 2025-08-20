using System.Linq;
using NUnit.Framework;

namespace Test.Logic.Modules.Domain.Autenticacao.WBS
{
    [TestFixture]
    public partial class UsuarioWbsTest
    {
        [Test]
        public void Ao_Invocar_O_AdicionarUrl_E_O_Objeto_Ja_Possuir_A_Url_Retornar_Quebra_De_Regra()
        {

            var usuario = UsuarioTeste();
            var url = usuario.Urls.First();
            usuario.AdicionarUrl(url.Url,1);

            Assert.False(usuario.EhValido,usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_AdicionarUrl_E_O_Objeto_Não_Possuir_A_Url_Retornar_Sucesso()
        {
            var usuario = UsuarioTeste();
            usuario.AdicionarUrl("Teste URL", 1);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_AdicionarUrl_Verifica_Se_A_Url_Foi_Adicioanda()
        {

            var usuario = UsuarioTeste();
            usuario.AdicionarUrl("Teste URL", 1);

            Assert.True(usuario.PossuiUrlAtiva("Teste URL"), usuario.ObterMensagensPorExtenso());
        }

    }
}
