using System;
using System.Linq;
using Business.Architecture;
using Domain.Logic.Entities.Galera.Financeiro;
using Repository.Logic.Modules.Galera.Financeiro;
using Repository.Logic.Modules.IGalera.IFinanceiro;

namespace Business.Logic.Galera.Financeiro
{
    public class BoletoRetornoGaleraBusiness : BaseBusiness<BoletoRetornoGaleraPoco>, IDisposable
    {
        protected IBoletoRetornoGaleraRepository _repository;
        protected IBoletoRetornoGaleraRepository repository { get { return _repository ?? (_repository = new BoletoRetornoGaleraRepository()); } }

        public BoletoRetornoGaleraPoco Obter(int codigo)
        {
            return repository.Obter(x => x.Codigo == codigo);
        }

        public BoletoRetornoGaleraPoco ObterPorRetornoBancario(int numeroRetorno)
        {
            return repository.Obter(x => x.NumeroRetorno == numeroRetorno);
        }

        public IQueryable<BoletoRetornoGaleraPoco> ObterTodos()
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

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}
