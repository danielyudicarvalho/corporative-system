namespace Domain.Logic.Interfaces.Service.Modules.Financeiro
{
    using Entities.Financeiro;
    using Architecture;
    using System;

    public interface IINPCService : IBaseService<INPC>
    {
        decimal CalcularINPC(DateTime dataInicial, DateTime dataFinal, decimal valor);
    }
}