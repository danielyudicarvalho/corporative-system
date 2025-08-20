using System;

namespace Core.Logic.Poco.ESaniagro.Produtos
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