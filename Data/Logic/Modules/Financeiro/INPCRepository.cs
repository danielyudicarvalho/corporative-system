namespace Data.Logic.Modules.Financeiro
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class INPCRepository : BaseRepositorio<INPC, ECreaContext>, IINPCRepository
    {
        public IQueryable<INPC> ObterAtivos()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoINPC.ATIVO);
        }

        public List<INPC> ObterAtivosPorPeriodo(DateTime dataInicio, DateTime dataFinal)
        {
            //Seta o dia para 1 pois o que importa é somente o mês e ano
            dataInicio = new DateTime(dataInicio.Year, dataInicio.Month, 1);
            dataFinal = new DateTime(dataFinal.Year, dataFinal.Month, 1).AddMonths(-1);

            var inpc = ObterAtivos().Where(x => x.AnoReferencia >= dataInicio.Year && x.AnoReferencia <= dataFinal.Year).ToList();

            if (!inpc.Any()) return inpc;

            inpc = inpc.Where(i => i.DataInpc(dataInicio.Day) >= dataInicio && i.DataInpc(dataFinal.Day) <= dataFinal).OrderBy(i => i.AnoReferencia).ThenBy(i => i.MesReferencia).ToList();
            return inpc;
        }
    }
}