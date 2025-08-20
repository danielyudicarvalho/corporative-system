namespace Application.Logic.SistemaLegado.Financeiro
{
    using Architecture;
    using Domain.Logic.Entities.Galera.Financeiro;
    using Domain.Logic.Interfaces.Service.Modules.SistemaLegado.Financeiro;
    using Interfaces.Modules.SistemaLegado.Financeiro;
    using System.Linq;

    public class AnuidadeEmpresaSistemaLegadoApplication : BaseApplication<AnuidadeEmpresaGaleraPoco>, IAnuidadeEmpresaSistemaLegadoApplication
    {
        private readonly IAnuidadeEmpresaSistemaLegadoService service;

        public AnuidadeEmpresaSistemaLegadoApplication(IAnuidadeEmpresaSistemaLegadoService service)
        {
            this.service = service;
        }

        public IQueryable<AnuidadeEmpresaGaleraPoco> ObterAnuidadesPorCnpjEExercicios(string cnpj, int[] exercicios)
        {
            return service.ObterAnuidadesPorCnpjEExercicios(cnpj, exercicios);
        }
    }
}