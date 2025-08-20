namespace Domain.Logic.Services.SistemaLegado.Cadastro
{
    using Architecture;
    using Entities.Galera;
    using Interfaces.Service.Modules.SistemaLegado.Cadastro;
    using Interfaces.Repository.Modules.SistemaLegado.Cadastro;
    using System.Linq;

    public class EmpresaSistemaLegadoService : BaseService<EmpresaSistemaLegado>, IEmpresaSistemaLegadoService
    {
        private readonly IEmpresaSistemaLegadoRepository repository;

        public EmpresaSistemaLegadoService(IEmpresaSistemaLegadoRepository repository) : base(repository)
        {
            this.repository = repository;
        }

        public IQueryable<EmpresaSistemaLegado> ObterEmpresasAtivasComVinculoNaTabelaAnuidade(int[] exercicios)
        {
            return repository.ObterEmpresasAtivasComVinculoNaTabelaAnuidade(exercicios);
        }
    }
}