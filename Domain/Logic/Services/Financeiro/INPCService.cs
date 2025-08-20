namespace Domain.Logic.Services.Financeiro
{
    using Architecture;
    using Entities.Financeiro;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.Financeiro;
    using System;
    using static System.DateTime;

    public class INPCService : BaseService<INPC>, IINPCService
    {
        private new readonly IINPCRepository _repository;

        public INPCService(IINPCRepository repository) : base(repository)
        {
            _repository = repository;
        }

        public decimal CalcularINPC(DateTime dataInicial, DateTime dataFinal, decimal valor)
        {
            if (dataInicial == MinValue || dataFinal == MinValue) return 0;

            return new INPC().CalcularINPC(dataInicial, dataFinal, valor, _repository.ObterAtivosPorPeriodo(dataInicial, dataFinal));
        }
    }
}