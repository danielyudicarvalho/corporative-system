namespace Test.Logic.Builders.Financeiro
{
    using System;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Financeiro;
    internal class INPCBuilder
    {
        private int mesReferencia;
        private int anoReferencia;
        private decimal porcentagem;
        private ESituacaoINPC situacaoValorID;
        private List<INPC> inpcs = new List<INPC>();

        internal static INPCBuilder CriarUmNovoInpcBuilder()
        {
            return new INPCBuilder();
        }

        internal INPCBuilder ComMesReferencia(int mesReferencia)
        {
            this.mesReferencia = mesReferencia;
            return this;
        }

        internal INPCBuilder ComAnoReferencia(int anoReferencia)
        {
            this.anoReferencia = anoReferencia;
            return this;
        }

        internal INPCBuilder ComPorcentagem(decimal porcentagem)
        {
            this.porcentagem = porcentagem;
            return this;
        }

        internal INPCBuilder ComSituacaoValorID(ESituacaoINPC situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }
        internal INPC Criar()
        {
            return new INPC
            {
                MesReferencia = mesReferencia,
                AnoReferencia = anoReferencia,
                Porcentagem = porcentagem,
                SituacaoValorID = situacaoValorID
            };
        }

        internal List<INPC> CriarUmaListaPorPeriodo(DateTime dataInicial, DateTime dataFinal)
        {
            inpcs.Clear();

            var randon = new Random();

            foreach (var data in ListaDeMeses(dataInicial, dataFinal))
            {
                inpcs.Add(new INPC
                {
                    AnoReferencia = data.Year,
                    MesReferencia = data.Month,
                    SituacaoValorID = ESituacaoINPC.ATIVO,
                    Porcentagem = decimal.Round((decimal) randon.NextDouble(),2)
                });
            }

            return inpcs;
        }

        private IEnumerable<DateTime> ListaDeMeses(DateTime dataInicial, DateTime dataFinal)
        {
            for (var date = dataInicial.Date; date.Date <= dataFinal.Date; date = date.AddMonths(1)) yield
                return date;
        }


    }
}
