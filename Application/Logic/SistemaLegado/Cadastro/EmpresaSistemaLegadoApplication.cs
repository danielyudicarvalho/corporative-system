namespace Application.Logic.SistemaLegado.Cadastro
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Galera;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Cadastro;
    using Domain.Logic.Interfaces.Service.Modules.SistemaLegado.Cadastro;
    using Interfaces.Modules.SistemaLegado.Cadastro;
    using System.Linq;

    public class EmpresaSistemaLegadoApplication : BaseApplication<EmpresaSistemaLegado>, IEmpresaSistemaLegadoApplication
    {
        private readonly IEmpresaSistemaLegadoService _service;
        private readonly IEmpresaSistemaLegadoRepository _repository;

        public EmpresaSistemaLegadoApplication(IEmpresaSistemaLegadoService service, IEmpresaSistemaLegadoRepository repository)
        {
            _service = service;
            _repository = repository;
        }

        public IQueryable<EmpresaSistemaLegado> ObterEmpresasAtivasComVinculoNaTabelaAnuidade(int[] exercicios)
        {
            return _service.ObterEmpresasAtivasComVinculoNaTabelaAnuidade(exercicios);
        }

        public EmpresaSistemaLegado ObterPorCnpj(string cnpj)
        {
            return _repository.ObterPorCnpj(cnpj.RemoveMascara());
        }
    }
}