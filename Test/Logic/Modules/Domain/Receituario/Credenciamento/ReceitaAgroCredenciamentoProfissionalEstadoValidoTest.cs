using System;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Receituario.Credenciamento;
using NUnit.Framework;
using Test.Logic.Builders.Receituario.Credenciamento;

namespace Test.Logic.Modules.Domain.Receituario.Credenciamento
{
    [TestFixture]
    public class ReceitaAgroCredenciamentoProfissionalEstadoValidoTest
    {
        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_Situação_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var credenciamento = CredenciamentoProfissionalTeste();
            credenciamento.SituacaoValorID = 0;

            Assert.False(credenciamento.EstadoValido(), credenciamento.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_UsuarioCadastroID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var credenciamento = CredenciamentoProfissionalTeste();
            credenciamento.UsuarioCadastroID = 0;

            Assert.False(credenciamento.EstadoValido(), credenciamento.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_DataCadastro_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var credenciamento = CredenciamentoProfissionalTeste();
            credenciamento.DataCadastro = DateTime.MinValue;

            Assert.False(credenciamento.EstadoValido(), credenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_ProfissionalSistemaID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var credenciamento = CredenciamentoProfissionalTeste();
            credenciamento.ProfissionalSistemaID = 0;

            Assert.False(credenciamento.EstadoValido(), credenciamento.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Objeto_Satisfacam_Todas_As_Regras_De_Negócio_Retornar_Sucesso()
        {
            var credenciamento = CredenciamentoProfissionalTeste();

            Assert.True(credenciamento.EstadoValido(), credenciamento.ObterMensagensPorExtenso());
        }

        private ReceitaAgroCredenciamentoProfissional CredenciamentoProfissionalTeste()
        {
            return ReceitaAgroCredenciamentoProfissionalBuilder
                .CriarUmaNovaReceitaAgroCredenciamentoProfissional()
                .ComUsuarioCadastroID(5)
                .ComDataCadastro(DateTime.Today)
                .ComReceitaAgroCredenciamentoID(1)
                .ComSituacao(ESituacaoReceitaAgroCredenciamentoProfissional.ATIVO)
                .ComProfissionalSistemaID(15)
                .Criar();
        }
    }
}
