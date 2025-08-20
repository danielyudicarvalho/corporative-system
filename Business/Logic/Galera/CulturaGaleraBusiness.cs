namespace Business.Logic.Galera
{
    using Architecture;
    using Domain.Logic.Entities.Galera;
    using Repository.Logic.Modules.Galera;
    using Repository.Logic.Modules.IGalera;
    using System;
    using System.Linq;

    public class CulturaGaleraBusiness : BaseBusiness<CulturaGaleraPoco>
    {
        protected readonly ICulturaGaleraRepository repository;
        
        public CulturaGaleraBusiness()
        {
            repository = new CulturaGaleraRepository();
        }

        public CulturaGaleraPoco Obter(long codigo)
        {
            return repository.Obter(x => x.Codigo == codigo);
        }

        public IQueryable<CulturaGaleraPoco> ObterTodos()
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
