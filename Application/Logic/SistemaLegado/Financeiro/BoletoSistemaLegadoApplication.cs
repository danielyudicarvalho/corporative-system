namespace Application.Logic.SistemaLegado.Financeiro
{
    using Architecture;
    using Domain.Logic.Entities.Galera.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Financeiro;
    using Interfaces.Modules.SistemaLegado.Financeiro;

    public class BoletoSistemaLegadoApplication : BaseApplication<BoletoGaleraPoco>, IBoletoSistemaLegadoApplication
    {
        private readonly IBoletoSistemaLegadoRepository _repository;

        public BoletoSistemaLegadoApplication(IBoletoSistemaLegadoRepository repository)
        {
            _repository = repository;
        }

        public BoletoGaleraPoco ObterPorNossoNumero(string nossoNumero)
        {
            return _repository.ObterPorNossoNumero(nossoNumero);
        }
    }
}