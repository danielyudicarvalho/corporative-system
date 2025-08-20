namespace Business.Logic.Galera
{
    using Architecture;
    using Domain.Logic.Entities.Galera;
    using Repository.Logic.Modules.Galera;
    using Repository.Logic.Modules.IGalera;
    using System;
    using System.Linq;

    public class ArtAtividadeGaleraBusiness : BaseBusiness<ArtAtividadeGaleraPoco>
    {
        protected readonly IArtAtividadeGaleraRepository repository;
        
        public ArtAtividadeGaleraBusiness()
        {
            repository = new ArtAtividadeGaleraRepository();
        }

        public ArtAtividadeGaleraPoco Obter(int codigo)
        {
            return repository.Obter(x => x.Codigo == codigo);
        }

        public IQueryable<ArtAtividadeGaleraPoco> ObterAtividadesDaArt(long codigoArt)
        {
            return repository.ObterSomente(x => x.CodigoArt == codigoArt);
        }

        public IQueryable<CulturaGaleraPoco> ObterTodos()
        {
            throw new NotImplementedException();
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
