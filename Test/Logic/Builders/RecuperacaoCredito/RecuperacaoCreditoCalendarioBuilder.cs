namespace Test.Logic.Builders.RecuperacaoCredito
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.RecuperacaoCredito;
    internal class RecuperacaoCreditoCalendarioBuilder
    {
        private int recuperacaoCreditoCalendarioID;
        private int exercicio;
        private DateTime dataLimiteDebito;
        private int quantidadeMaximaParcelas;
        private DateTime dataInicio;
        private DateTime dataFim;
        private ESituacaoRecuperacaoCreditoCalendario situacaoValorID;
        private int usuarioCadastroID;
        private DateTime dataCadastro;

        internal static RecuperacaoCreditoCalendarioBuilder CriarUmaNovaRecuperacaoCreditoCalendarioBuilder()
        {
            return  new RecuperacaoCreditoCalendarioBuilder();
        }

        internal RecuperacaoCreditoCalendarioBuilder ComRecuperacaoCreditoCalendarioID(int recuperacaoCreditoCalendarioID)
        {
            this.recuperacaoCreditoCalendarioID = recuperacaoCreditoCalendarioID;
            return this;
        }

        internal RecuperacaoCreditoCalendarioBuilder ComExercicio(int exercicio)
        {
            this.exercicio = exercicio;
            return this;
        }


        internal RecuperacaoCreditoCalendarioBuilder ComDataLimiteDebito(DateTime dataLimiteDebito)
        {
            this.dataLimiteDebito = dataLimiteDebito;
            return this;
        }

        internal RecuperacaoCreditoCalendarioBuilder ComQuantidadeMaximaParcelas(int quantidadeMaximaParcelas)
        {
            this.quantidadeMaximaParcelas = quantidadeMaximaParcelas;
            return this;
        }


        internal RecuperacaoCreditoCalendarioBuilder ComDataInicio(DateTime dataInicio)
        {
            this.dataInicio = dataInicio;
            return this;
        }
        internal RecuperacaoCreditoCalendarioBuilder ComDataFim(DateTime dataFim)
        {
            this.dataFim = dataFim;
            return this;
        }

        internal RecuperacaoCreditoCalendarioBuilder ComSituacaoValorID(ESituacaoRecuperacaoCreditoCalendario situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }


        internal RecuperacaoCreditoCalendarioBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }


        internal RecuperacaoCreditoCalendarioBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }


        internal RecuperacaoCreditoCalendario Criar()
        {
            return new RecuperacaoCreditoCalendario
            {
                RecuperacaoCreditoCalendarioID = recuperacaoCreditoCalendarioID,
                Exercicio = exercicio,
                DataLimiteDebito = dataLimiteDebito,
                QuantidadeMaximaParcelas = quantidadeMaximaParcelas,
                DataInicio = dataInicio,
                DataFim = dataFim,
                SituacaoValorID = situacaoValorID,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro
            };
        }


    }

    
}
