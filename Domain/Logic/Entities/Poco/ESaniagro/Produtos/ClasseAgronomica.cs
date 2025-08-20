using System;

namespace Domain.Logic.Entities.Poco.ESaniagro.Produtos
{ 
    [Serializable]
    public class ClasseAgronomica
    {
        //[JsonProperty("grupoID")]
        public int GrupoID { get; set; }

        //[JsonProperty("descricao")]
        public string Descricao { get; set; }
    }    
}