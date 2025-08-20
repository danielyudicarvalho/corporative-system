using System.Linq;

namespace Business.Logic.Galera.Financeiro
{
    using System;
    using Architecture;
    using Domain.Logic.Entities.Galera.Financeiro;
    using Repository.Logic.Modules.Galera.Financeiro;
    using Repository.Logic.Modules.IGalera.IFinanceiro;

    public class RetnSegtuGaleraBussines : BaseBusiness<RetnSegtuGalera>
    {
        private readonly IRetnSegtuGaleraRepository repository;

        public RetnSegtuGaleraBussines()
        {
            repository = new RetnSegtuGaleraRepository();
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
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

        public IQueryable<RetnSegtuGalera> RetornosDeAnuidade(string numeroRegistro)
        {
            return repository.ObterSomente(x => new[] { numeroRegistro + "D", numeroRegistro + "P" }.Contains(x.Registro) && x.CodigoCedente == 73377);
        }
    }
}
