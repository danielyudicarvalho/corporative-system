using System.Runtime.Serialization;
using Wcf.DataContract.Architecture;

namespace Wcf.DataContract.ConfeaService
{
    [DataContract]
    public class ConsultaRnp : RetornoBase
    {
        [DataMember]
        public string Cpf { get; set; }

        [DataMember]
        public string Nome { get; set; }

        [DataMember]
        public string Rnp { get; set; }
    }
}