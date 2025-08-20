using System;
using System.Collections.Generic;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Autenticacao;
using NUnit.Framework;
using Test.Logic.Builders.Autenticacao.Usuario;

namespace Test.Logic.Modules.Domain.Autenticacao.WBS
{
    [TestFixture]
    public partial class UsuarioWbsTest
    {
        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_ChaveAcesso_Estiver_Vazio_Retornar_Quebra_De_Regra()
        {

            var usuario = UsuarioTeste();
            usuario.ChaveAcesso = Guid.Empty;

            Assert.False(usuario.EstadoValido(),usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_CpfCnpj_Estiver_Vazio_Retornar_Quebra_De_Regra()
        {

            var usuario = UsuarioTeste();
            usuario.CpfCnpj = null;

            Assert.False(usuario.EstadoValido(), usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_CpfCnpj_Estiver_Invalido_Retornar_Quebra_De_Regra()
        {

            var usuario = UsuarioTeste();
            usuario.CpfCnpj = "3565";

            Assert.False(usuario.EstadoValido(), usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_PessoaID_Estiver_Nulo_Retornar_Quebra_De_Regra()
        {

            var usuario = UsuarioTeste();
            usuario.PessoaID = null;

            Assert.False(usuario.EstadoValido(), usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_PessoaID_For_Zero_Retornar_Quebra_De_Regra()
        {

            var usuario = UsuarioTeste();
            usuario.PessoaID = 0;

            Assert.False(usuario.EstadoValido(), usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_SituaçãoValorID_For_Zero_Retornar_Quebra_De_Regra()
        {

            var usuario = UsuarioTeste();
            usuario.SituacaoValorID = 0;

            Assert.False(usuario.EstadoValido(), usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_UsuarioCadastroID_For_Zero_Retornar_Quebra_De_Regra()
        {

            var usuario = UsuarioTeste();
            usuario.UsuarioCadastroID = 0;

            Assert.False(usuario.EstadoValido(), usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_DataCadastro_Não_Foi_Informada_Retornar_Quebra_De_Regra()
        {

            var usuario = UsuarioTeste();
            usuario.DataCadastro = DateTime.MinValue;

            Assert.False(usuario.EstadoValido(), usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_Não_Possuir_Urls_Retornar_Quebra_De_Regra()
        {

            var usuario = UsuarioTeste();
            usuario.Urls = new List<UsuarioWbsUrl>();

            Assert.False(usuario.EstadoValido(), usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Objeto_Satisfaca_Todas_Regras_De_Negócio_Retornar_Sucesso()
        {
            var usuario = UsuarioTeste();

             Assert.True(usuario.EstadoValido(), usuario.ObterMensagensPorExtenso());
        }

        public UsuarioWbs UsuarioTeste()
        {

            var usuarioWbsUrl = UsuarioWbsUrlBuilder
                .CriarUmNovoUsuarioWbsUrl()
                .ComUrl("url")
                .ComDataCadastro(DateTime.Today)
                .ComUsuarioCadastroID(2)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            return  UsuarioWbsBuilder
                .CriarUmNovoUsuarioWbs()
                .ComChaveDeAcesso(Guid.NewGuid())
                .AdicionarUrl(usuarioWbsUrl)
                .ComSituacao(ESituacao.ATIVO)
                .ComCpfCnpj("64730847000104")
                .ComPessoaID(5)
                .ComDataCadastro(DateTime.Today)
                .ComUsuarioCadastroID(1)
                .Criar();
        }
    }
}
