namespace Domain.Logic.Entities.Poco.ESaniagro
{
    public class Paginacao
    {
        //[JsonProperty("temPrevio")]
        public string TemPrevio { get; set; }

        //[JsonProperty("temProximo")]
        public string TemProximo { get; set; }

        //[JsonProperty("paginaAtual")]
        public int PaginaAtual { get; set; }

        //[JsonProperty("totalRegistros")]
        public int TotalRegistros { get; set; }
    }
}