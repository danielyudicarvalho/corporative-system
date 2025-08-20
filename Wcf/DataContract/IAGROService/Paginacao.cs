using Newtonsoft.Json;

namespace Wcf.DataContract.IAGROService
{
    public class Paginacao
    {
        [JsonProperty("temPrevio")]
        public string TemPrevio { get; set; }

        [JsonProperty("temProximo")]
        public string TemProximo { get; set; }

        [JsonProperty("paginaAtual")]
        public int PaginaAtual { get; set; }

        [JsonProperty("totalRegistros")]
        public int TotalRegistros { get; set; }
    }
}