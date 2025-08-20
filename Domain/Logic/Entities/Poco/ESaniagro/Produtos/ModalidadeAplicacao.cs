using System;

namespace Domain.Logic.Entities.Poco.ESaniagro.Produtos
{
    [Serializable]
    public class ModalidadeAplicacao
    {
        //[JsonProperty("modalidadeAplicacaoID")]
        public int ModalidadeAplicacaoID { get; set; }

        //[JsonProperty("descricao")]
        public string Descricao { get; set; }
    }
}