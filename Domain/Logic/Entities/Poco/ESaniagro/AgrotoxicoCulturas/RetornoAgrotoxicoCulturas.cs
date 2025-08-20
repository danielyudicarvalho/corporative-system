using System;
using System.Collections.Generic;

namespace Domain.Logic.Entities.Poco.ESaniagro.AgrotoxicoCulturas
{
    [Serializable]
    public class RetornoAgrotoxicoCulturas : BaseRetorno
    {
        public List<Cultura> Culturas { get; set; }
    }    
}