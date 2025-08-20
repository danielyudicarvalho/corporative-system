using System.Runtime.Serialization;

namespace Wcf.DataContract.ProfissionalSistema
{ [DataContract]
    public class ProfissionalTituloMobile
    {
        [DataMember]
        public int ProfissionalTituloID { get; set; }
        [DataMember]
        public int PessoaID { get; set; }
        [DataMember]
        public string DescricaoTitulo { get; set; }
    }
}