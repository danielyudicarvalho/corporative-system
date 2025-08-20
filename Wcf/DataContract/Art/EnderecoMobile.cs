using System.Runtime.Serialization;

namespace Wcf.DataContract.Art
{
    [DataContract]
    public class EnderecoMobile
    {
        [DataMember]
        public int EnderecoArtID { get; set; }

        [DataMember]
        public string Logradouro { get; set; }

        [DataMember]
        public string Numero { get; set; }

        [DataMember]
        public string Cep { get; set; }

        [DataMember]
        public string Bairro { get; set; }

        [DataMember]
        public int? MunicipioID { get; set; }

        [DataMember]
        public string MunicipioNome { get; set; }

        [DataMember]
        public string Complemento { get; set; }

        [DataMember]
        public string Cidade { get; set; }

        [DataMember]
        public string Estado { get; set; }
    }
}