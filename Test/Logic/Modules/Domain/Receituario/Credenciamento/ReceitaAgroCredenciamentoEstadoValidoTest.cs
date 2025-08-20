using System;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Receituario.Credenciamento;
using NUnit.Framework;
using Test.Logic.Builders.Autenticacao.Usuario;
using Test.Logic.Builders.Receituario.Credenciamento;

namespace Test.Logic.Modules.Domain.Receituario.Credenciamento
{
    [TestFixture]
    public partial class ReceitaAgroCredenciamentoTest
    {
        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_Situação_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var credenciamento = ReceitaAgroCredenciamento();
            credenciamento.SituacaoValorID = 0;

            Assert.False(credenciamento.EstadoValido(), credenciamento.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_UsuarioCadastroID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var credenciamento = ReceitaAgroCredenciamento();
            credenciamento.UsuarioCadastroID = 0;

            Assert.False(credenciamento.EstadoValido(), credenciamento.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_DataCadastro_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var credenciamento = ReceitaAgroCredenciamento();
            credenciamento.DataCadastro = DateTime.MinValue;

            Assert.False(credenciamento.EstadoValido(), credenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_UsuarioWbs_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var credenciamento = ReceitaAgroCredenciamento();
            credenciamento.UsuarioWbs = null;

            Assert.False(credenciamento.EstadoValido(), credenciamento.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Objeto_Satisfacam_Todas_As_Regras_De_Negócio_Retornar_Sucesso()
        {
            var credenciamento = ReceitaAgroCredenciamento();

            Assert.True(credenciamento.EstadoValido(), credenciamento.ObterMensagensPorExtenso());
        }

        private ReceitaAgroCredenciamento ReceitaAgroCredenciamento()
        {
            var usuarioWbsUrl = UsuarioWbsUrlBuilder
                .CriarUmNovoUsuarioWbsUrl()
                .ComUrl("url")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var usuarioWbs = UsuarioWbsBuilder
                .CriarUmNovoUsuarioWbs()
                .ComChaveDeAcesso(Guid.NewGuid())
                .AdicionarUrl(usuarioWbsUrl)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            return ReceitaAgroCredenciamentoBuilder
                .CriarUmaNovaReceitaAgroCredenciamento()
                .ComSituacao(ESituacaoReceitaAgroCredenciamento.ATIVO)
                .ComReceitaAgroCredenciamentoID(10)
                .ComUsuarioWbs(usuarioWbs)
                .ComDataCadastro(DateTime.Today)
                .ComUsuarioCadastroID(5)
                .Criar();
        }
    }
}
