using System;
using System.Collections.Generic;

namespace Domain.Logic.Entities.Poco.ESaniagro.PragasDiagnosticos
{
    [Serializable]
    public class RetornoPragasDiagnosticos : BaseRetorno
    {
        public List<PragaDiagnostico> PragasDiagnosticos { get; set; }
    }    
}