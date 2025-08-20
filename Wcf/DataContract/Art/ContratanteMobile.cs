using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Wcf.DataContract.Art
{
    [DataContract]
    public class ContratanteMobile
    {
        public ContratanteMobile()
        {
            EnderecosObra = new List<EnderecoMobile>();
        }

        [DataMember]
        public int ContratanteArtID { get; set; }

        [DataMember]
        public int ArtID { get; set; }

        [DataMember]
        public string NomeContratante { get; set; }

        [DataMember]
        public string CpfCnpjContratante { get; set; }

        [DataMember]
        public int TipoContratanteValorID { get; set; }

        [DataMember]
        public List<EnderecoMobile> EnderecosObra { get; set; }
    }
}