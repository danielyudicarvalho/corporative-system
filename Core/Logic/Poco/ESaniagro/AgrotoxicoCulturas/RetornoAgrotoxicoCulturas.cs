using System;
using System.Collections.Generic;

namespace Core.Logic.Poco.ESaniagro.AgrotoxicoCulturas
{
    [Serializable]
    public class RetornoAgrotoxicoCulturas : BaseRetorno
    {
        public List<Cultura> Culturas { get; set; }
    }    
}