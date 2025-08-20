using Newtonsoft.Json;

namespace Wcf.DataContract.IAGROService
{
    public class Status
    {
        [JsonProperty("codigo")]
        public int Codigo { get; set; }
        [JsonProperty("mensagem")]
        public string Mensagem { get; set; }
    }    
}