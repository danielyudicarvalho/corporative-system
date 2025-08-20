namespace Business.Logic.Galera
{
    using Architecture;
    using Domain.Logic.Entities.Galera;
    using Repository.Logic.Modules.Galera;
    using Repository.Logic.Modules.IGalera;
    using System;
    using System.Linq;

    public class DiagnosticoGaleraBusiness : BaseBusiness<DiagnosticoGaleraPoco>
    {
        protected readonly IDiagnosticoGaleraRepository repository;
        
        public DiagnosticoGaleraBusiness()
        {
            repository = new DiagnosticoGaleraRepository();
        }
        
        public DiagnosticoGaleraPoco Obter(long codigo)
        {
            return repository.Obter(x => x.Codigo == codigo);
        }

        public IQueryable<DiagnosticoGaleraPoco> ObterTodos()
        {
            return repository.ObterTodos();
        }
        
        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }        
    }
}
