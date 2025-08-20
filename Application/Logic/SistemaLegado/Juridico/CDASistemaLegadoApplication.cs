namespace Application.Logic.SistemaLegado.Juridico
{
    using Architecture;
    using Domain.Logic.Entities.Galera;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Juridico;
    using Interfaces.Modules.SistemaLegado.Juridico;
    using System.Collections.Generic;

    public class CDASistemaLegadoApplication : BaseApplication<CDAGaleraPoco>, ICDASistemaLegadoApplication
    {
        private readonly ICDASistemaLegadoRepository _repository;

        public CDASistemaLegadoApplication(ICDASistemaLegadoRepository repository)
        {
            _repository = repository;
        }

        public List<CDAGaleraPoco> ObterTodasPorNumeroProcessoCpfCnpjNumeroCertidao(CDAGaleraPoco cdaGaleraPoco)
        {
            return _repository.ObterTodasPorNumeroProcessoCpfCnpjNumeroCertidao(cdaGaleraPoco);
        }
    }
}