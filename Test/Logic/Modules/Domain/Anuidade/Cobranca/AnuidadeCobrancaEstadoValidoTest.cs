namespace Test.Logic.Modules.Domain.Anuidade.Cobranca
{
    using Builders.Anuidade.Cobranca;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Anuidade.Cobranca;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    public partial class AnuidadeCobrancaTest
    {
        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_EmpresaID_E_Profissional_ID_Não_Estiverem_Preenchidos_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaTeste();
            cobranca.EmpresaSistemaID = null;
            cobranca.ProfissionalSistemaID = null;

            Assert.False(cobranca.EstadoValido(), cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_EmpresaID_E_Profissional_ID_Estiverem_Preenchidos_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaTeste();
            cobranca.EmpresaSistemaID = 5;
            cobranca.ProfissionalSistemaID = 6;

            Assert.False(cobranca.EstadoValido(), cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_Possuir_Exercício_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaTeste();
            cobranca.Exercicios.Clear();

            Assert.False(cobranca.EstadoValido(), cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Exercício_Informado_Estiver_Invalido_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaTeste();
            cobranca.Exercicios.First().Exercicio = 0;

            Assert.False(cobranca.EstadoValido(), cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_SituaçãoValorID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaTeste();
            cobranca.SituacaoValorID = 0;

            Assert.False(cobranca.EstadoValido(), cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_DataCadastro_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaTeste();
            cobranca.DataCadastro = MinValue;

            Assert.False(cobranca.EstadoValido(), cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_UsuarioCadastroID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaTeste();
            cobranca.UsuarioCadastroID = 0;

            Assert.False(cobranca.EstadoValido(), cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_Que_Satisfacam_Todas_Regras_Retornar_Sucesso()
        {
            var cobranca = AnuidadeCobrancaTeste();

            Assert.True(cobranca.EstadoValido(), cobranca.ObterMensagensPorExtenso());
        }

        private AnuidadeCobranca AnuidadeCobrancaTeste()
        {
            var exercicio = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComExercicio(Today.AddYears(-1).Year)
                .ComAnuidadeCobrancaExercicioID(1)
                .ComUsuarioCadastroID(5)
                .ComDataCadastro(Today)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .Criar();

            return AnuidadeCobrancaBuilder.CriarUmaNovaAnuidadeCobranca()
                .ComUsuarioCadastroID(15)
                .ComDataCadastro(Today)
                .ComAnuidadeCobrancaID(1)
                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.AGUARDANDO_NOTIFICAÇÂO_DE_LANÇAMENTO)
                .ComDataAtualizacao(Today)
                .ComProfissionalSistemaID(5)
                .ComJustificativa("Teste")
                .ComProcessoMotivoID(2)
                .AdicionarExercicio(exercicio)
                .Criar();
        }
    }
}