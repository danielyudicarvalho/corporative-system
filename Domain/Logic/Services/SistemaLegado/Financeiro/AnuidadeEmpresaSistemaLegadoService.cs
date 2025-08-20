namespace Domain.Logic.Services.SistemaLegado.Financeiro
{
    using Architecture;
    using Entities.Galera.Financeiro;
    using Interfaces.Repository.Modules.SistemaLegado.Financeiro;
    using Interfaces.Service.Modules.SistemaLegado.Financeiro;
    using System.Linq;

    public class AnuidadeEmpresaSistemaLegadoService : BaseService<AnuidadeEmpresaGaleraPoco>, IAnuidadeEmpresaSistemaLegadoService
    {
        private readonly IAnuidadeEmpresaSistemaLegadoRepository repository;

        public AnuidadeEmpresaSistemaLegadoService(IAnuidadeEmpresaSistemaLegadoRepository repository) : base(repository)
        {
            this.repository = repository;
        }

        public IQueryable<AnuidadeEmpresaGaleraPoco> ObterAnuidadesPorCnpjEExercicios(string cnpj, int[] exercicios)
        {
            return repository.ObterAnuidadesPorCnpjEExercicios(cnpj, exercicios);
        }
    }
}