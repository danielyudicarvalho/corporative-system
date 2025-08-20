namespace Test.Logic.Modules.Domain.Anuidade.Cobranca
{
    using Builders.Anuidade.Cobranca;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Anuidade.Cobranca;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public class AnuidadeCobrancaExercicioEstadoValidoTest
    {
        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_Não_Informar_O_Exercício_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaExercicioTeste();
            cobranca.Exercicio = 0;

            cobranca.EstadoValido();

            Assert.False(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Validar_Exercício_E_O_Exercício_Informado_For_Maior_Que_O_Ano_Anterior_Ao_Atual_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaExercicioTeste();
            cobranca.Exercicio = Today.Year;

            cobranca.ValidarExercicio();

            Assert.False(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
        }

        //[Test]
        //public void Ao_Invocar_O_Validar_Exercício_E_O_Exercício_Informado_For_Menor_Que_Dois_Anos_Anteriores_Ao_Atual_Retornar_Quebra_De_Regra()
        //{
        //    var cobranca = AnuidadeCobrancaExercicioTeste();
        //    cobranca.Exercicio = DateTime.Today.AddYears(-3).Year;

        //    cobranca.ValidarExercicio();

        //    Assert.False(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
        //}

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_SituaçãoValorID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaExercicioTeste();
            cobranca.SituacaoValorID = 0;

            cobranca.EstadoValido();

            Assert.False(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_DataCadastro_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaExercicioTeste();
            cobranca.DataCadastro = MinValue;

            cobranca.EstadoValido();

            Assert.False(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Campo_UsuarioCadastroID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var cobranca = AnuidadeCobrancaExercicioTeste();
            cobranca.UsuarioCadastroID = 0;

            cobranca.EstadoValido();

            Assert.False(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_Que_Satisfacam_Todas_Regras_Retornar_Sucesso()
        {
            var cobranca = AnuidadeCobrancaExercicioTeste();

            cobranca.EstadoValido();

            Assert.True(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
        }

        private AnuidadeCobrancaExercicio AnuidadeCobrancaExercicioTeste()
        {
            return AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComExercicio(Today.AddYears(-1).Year)
                .ComAnuidadeCobrancaExercicioID(1)
                .ComUsuarioCadastroID(5)
                .ComDataCadastro(Today)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .Criar();
        }
    }
}