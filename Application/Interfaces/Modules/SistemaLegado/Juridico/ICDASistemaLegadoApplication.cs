namespace Application.Interfaces.Modules.SistemaLegado.Juridico
{
    using Architecture;
    using Domain.Logic.Entities.Galera;
    using System.Collections.Generic;

    public interface ICDASistemaLegadoApplication : IBaseApplication<CDAGaleraPoco>
    {
        List<CDAGaleraPoco> ObterTodasPorNumeroProcessoCpfCnpjNumeroCertidao(CDAGaleraPoco cdaGaleraPoco);
    }
}