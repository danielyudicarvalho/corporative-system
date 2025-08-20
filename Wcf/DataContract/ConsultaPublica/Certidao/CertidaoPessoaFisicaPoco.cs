namespace Wcf.DataContract.ConsultaPublica.Certidao
{
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    [DataContract]
    public class CertidaoPessoaFisicaPoco
    {
        public CertidaoPessoaFisicaPoco()
        {
            Cats = new List<CertidaoAcervoTecnicoPoco>();
        }

        [DataMember]
        public string Numero { get; set; }

        [DataMember]
        public string TipoCertidaoPFValorID { get; set; }

        [DataMember]
        public string Nome { get; set; }

        [DataMember]
        public string NumeroVisto { get; set; }

        [DataMember]
        public string NumeroRegistro { get; set; }

        [DataMember]
        public string RegistroNacionalProfissional { get; set; }

        [DataMember]
        public string Titulo { get; set; }

        [DataMember]
        public string InformacoesComplementares { get; set; }

        [DataMember]
        public int? SeloInicial { get; set; }

        [DataMember]
        public int? SeloFinal { get; set; }

        [DataMember]
        public string DataValidade { get; set; }

        [DataMember]
        public string SituacaoValorID { get; set; }

        [DataMember]
        public List<CertidaoAcervoTecnicoPoco> Cats { get; set; }
    }
}