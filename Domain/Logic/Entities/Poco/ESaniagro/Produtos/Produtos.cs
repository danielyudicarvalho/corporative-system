using System;
using System.Collections.Generic;

namespace Domain.Logic.Entities.Poco.ESaniagro.Produtos
{
    [Serializable]
    public class Produtos
    {
        //[JsonProperty("produtoID")]
        public int ProdutoID { get; set; }
                
        //[JsonProperty("nomeComercialProduto")]
        public string NomeComercialProduto { get; set; }
        
        //[JsonProperty("intervaloReentrada")]
        public int? IntervaloReentrada { get; set; }

        //[JsonProperty("classesAgronomicas")]
        public List<ClasseAgronomica> ClassesAgronomicas { get; set; }

        //[JsonProperty("classeToxicologica")]
        public ClasseToxicologica ClasseToxicologica { get; set; }

        //[JsonProperty("modalidadesAplicacao")]
        public List<ModalidadeAplicacao> ModalidadesAplicacao { get; set; }
    }    
}