namespace Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Juridico
{
    using Architecture;
    using Entities.Galera;
    using System.Collections.Generic;

    public interface ICDASistemaLegadoRepository : IBaseRepositorio<CDAGaleraPoco>
    {
        List<CDAGaleraPoco> ObterTodasPorNumeroProcessoCpfCnpjNumeroCertidao(CDAGaleraPoco cdaGaleraPoco);
    }
}