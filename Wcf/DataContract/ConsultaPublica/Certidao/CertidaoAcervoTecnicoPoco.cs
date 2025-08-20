namespace Wcf.DataContract.ConsultaPublica.Certidao
{
    using System.Runtime.Serialization;

    [DataContract]
    public class CertidaoAcervoTecnicoPoco
    {
        [DataMember]
        public string InformacoesComplementares { get; set; }

        [DataMember]
        public ArtPoco Art { get; set; }
    }
}