using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace Wcf.DataContract.IAGROService.AgrotoxicoCulturas
{
    [DataContract]
    public class Cultura
    {        
        [DataMember, JsonProperty("id")]
        public int ID { get; set; }

        [DataMember, JsonProperty("nome")]
        public string Nome { get; set; }        
    }    
}