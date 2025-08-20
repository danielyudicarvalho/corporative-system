using System;
using System.Collections.Generic;

namespace Core.Logic.Poco.ESaniagro.PragasDiagnosticos
{
    [Serializable]
    public class RetornoPragasDiagnosticos : BaseRetorno
    {
        public List<PragaDiagnostico> PragasDiagnosticos { get; set; }
    }    
}