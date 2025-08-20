using Newtonsoft.Json;
using System.Collections.Generic;

namespace Wcf.DataContract.IAGROService.AgrotoxicoCulturas
{
    public class RetornoAgrotoxicoCulturas
    {
        [JsonProperty("data")]
        public List<Cultura> Culturas { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }

        [JsonProperty("linkCreate")]
        public string LinkCreate { get; set; }

        [JsonProperty("pagination")]
        public Paginacao Paginacao { get; set; }
    }    
}