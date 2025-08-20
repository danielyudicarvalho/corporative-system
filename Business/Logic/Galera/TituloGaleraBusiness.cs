namespace Business.Logic.Galera
{
    using Architecture;
    using Domain.Logic.Entities.Galera;
    using Repository.Logic.Modules.Galera;
    using Repository.Logic.Modules.IGalera;
    using System;
    using System.Linq;

    public class TituloGaleraBusiness : BaseBusiness<TituloProfissionalSistemaLegado>
    {
        protected readonly ITituloGaleraRepository repository;
        
        public TituloGaleraBusiness()
        {
            repository = new TituloGaleraRepository();
        }

        public TituloProfissionalSistemaLegado Obter(long codigo)
        {
            return repository.Obter(x => x.Codigo == codigo);
        }

        public IQueryable<TituloProfissionalSistemaLegado> ObterTodos()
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
