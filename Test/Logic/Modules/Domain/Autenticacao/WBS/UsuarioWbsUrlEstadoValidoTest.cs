using System;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Autenticacao;
using NUnit.Framework;
using Test.Logic.Builders.Autenticacao.Usuario;

namespace Test.Logic.Modules.Domain.Autenticacao.WBS
{
    [TestFixture]
    public class UsuarioWbsUrlEstadoValidoTest
    {
        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_Url_Estiver_Vazio_Retornar_Quebra_De_Regra()
        {

            var url = UrlTeste();
            url.Url = string.Empty;

            Assert.False(url.EstadoValido(), url.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_SituaçãoValorID_Estiver_Vazio_Retornar_Quebra_De_Regra()
        {

            var url = UrlTeste();
            url.SituacaoValorID = 0;

            Assert.False(url.EstadoValido(), url.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_DataCadastro_Estiver_Vazio_Retornar_Quebra_De_Regra()
        {

            var url = UrlTeste();
            url.DataCadastro = DateTime.MinValue;

            Assert.False(url.EstadoValido(), url.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_UsuarioCadastroID_Estiver_Vazio_Retornar_Quebra_De_Regra()
        {

            var url = UrlTeste();
            url.UsuarioCadastroID = 0;

            Assert.False(url.EstadoValido(), url.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Objeto_Satisfaca_Todas_Regras_De_Negócio_Retornar_Sucesso()
        {

            var url = UrlTeste();

            Assert.True(url.EstadoValido(), url.ObterMensagensPorExtenso());
        }

        public UsuarioWbsUrl UrlTeste()
        {
            return UsuarioWbsUrlBuilder
                .CriarUmNovoUsuarioWbsUrl()
                .ComUrl("url")
                .ComDataCadastro(DateTime.Today)
                .ComUsuarioCadastroID(2)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
        }

    }
}
