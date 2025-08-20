using System.Collections.Generic;
using System.Runtime.Serialization;
using Wcf.DataContract.Architecture;

namespace Wcf.DataContract.IAGROService.AgrotoxicoCulturas
{
    [DataContract]
    public class ConsultaCulturas : RetornoBase
    {
        [DataMember]
        public List<Cultura> Culturas { get; set; }
    }
}