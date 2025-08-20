namespace Test.Logic.Builders.GestaoPessoal.Colaborador
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Acesso;
    using System;

    public class ColaboradorAcessoForaExpedienteBuilder
    {
        private int colaboradorAcessoForaExpedienteID;
        private int colaboradorID;
        private DateTime dataInicio;
        private DateTime dataFinal;
        private ESituacaoColaboradorAcesso situacaoValorID;

        internal static ColaboradorAcessoForaExpedienteBuilder CriarUmAcesso() 
        { 
            return new ColaboradorAcessoForaExpedienteBuilder();
        }

        internal ColaboradorAcessoForaExpedienteBuilder ComColaboradorAcessoForaExpedienteID(int colaboradorAcessoForaExpedienteID)
        {
            this.colaboradorAcessoForaExpedienteID = colaboradorAcessoForaExpedienteID;
            return this;
        }

        internal ColaboradorAcessoForaExpedienteBuilder ComColaboradorID(int colaboradorID)
        {
            this.colaboradorID = colaboradorID;
            return this;
        }

        internal ColaboradorAcessoForaExpedienteBuilder ComDataInicio(DateTime dataInicio)
        {
            this.dataInicio = dataInicio;
            return this;
        }

        internal ColaboradorAcessoForaExpedienteBuilder ComDataFinal(DateTime dataFinal)
        {
            this.dataFinal = dataFinal;
            return this;
        }


        internal ColaboradorAcessoForaExpedienteBuilder ComSituacaoValorID(ESituacaoColaboradorAcesso situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal ColaboradorAcessoForaExpediente Criar()
        {

            return new ColaboradorAcessoForaExpediente
            {
                ColaboradorAcessoForaExpedienteID = colaboradorAcessoForaExpedienteID,
                ColaboradorID = colaboradorID,
                DataInicio = dataInicio,
                DataFinal = dataFinal,
                SituacaoValorID = situacaoValorID
            };
        }
    }
}
