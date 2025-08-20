using System;

namespace Test.Logic.Builders.Anuidade.Cobranca
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Anuidade.Cobranca;

    internal class AnuidadeCobrancaExercicioBuilder
    {
        private int _anuidadeCobrancaExercicioID;
        private int _anuidadeCobrancaID;
        private int _exercicio;
        private ESituacaoAnuidadeCobrancaExercicio _situacaoValorID;
        private int usuarioCadastroID;
        private DateTime dataCadastro;
        private AnuidadeCobranca _anuidadeCobranca;

        internal static AnuidadeCobrancaExercicioBuilder CriarUmaNovaAnuidadeCobrancaExercicio()
        {
            return new AnuidadeCobrancaExercicioBuilder();
        }

        internal AnuidadeCobrancaExercicioBuilder ComAnuidadeCobrancaExercicioID(int anuidadeCobrancaExercicioID)
        {
            _anuidadeCobrancaExercicioID = anuidadeCobrancaExercicioID;
            return this;
        }

        internal AnuidadeCobrancaExercicioBuilder ComAnuidadeCobrancaID(int anuidadeCobrancaID)
        {
            _anuidadeCobrancaID = anuidadeCobrancaID;
            return this;
        }

        internal AnuidadeCobrancaExercicioBuilder ComAnuidadeCobranca(AnuidadeCobranca anuidadeCobranca)
        {
            _anuidadeCobranca = anuidadeCobranca;
            _anuidadeCobrancaID = anuidadeCobranca.AnuidadeCobrancaID;
            return this;
        }

        internal AnuidadeCobrancaExercicioBuilder ComExercicio(int exercicio)
        {
            _exercicio = exercicio;
            return this;
        }

        internal AnuidadeCobrancaExercicioBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        internal AnuidadeCobrancaExercicioBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal AnuidadeCobrancaExercicioBuilder ComSituacao(ESituacaoAnuidadeCobrancaExercicio situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal AnuidadeCobrancaExercicio Criar()
        {
            return new AnuidadeCobrancaExercicio
            {
                SituacaoValorID = _situacaoValorID,
                AnuidadeCobranca = _anuidadeCobranca,
                AnuidadeCobrancaID = _anuidadeCobrancaID,
                AnuidadeCobrancaExercicioID = _anuidadeCobrancaExercicioID,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro,
                Exercicio = _exercicio
            };
        }
    }
}