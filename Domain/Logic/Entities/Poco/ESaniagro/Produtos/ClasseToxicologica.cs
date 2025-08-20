using System;

namespace Domain.Logic.Entities.Poco.ESaniagro.Produtos
{ 
    [Serializable]
    public class ClasseToxicologica
    {
        //[JsonProperty("classeToxicologicaID")]
        public int ClasseToxicologicaID { get; set; }

        //[JsonProperty("nome")]
        public string Nome { get; set; }
    }    
}