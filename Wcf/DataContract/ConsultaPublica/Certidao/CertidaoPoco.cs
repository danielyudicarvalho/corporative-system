namespace Wcf.DataContract.ConsultaPublica.Certidao
{
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    [DataContract]
    public class CertidaoPoco
    {
        public CertidaoPoco()
        {
            Erros = new List<string>();
        }

        [DataMember]
        public string TipoCertidao { get; set; }

        [DataMember]
        public bool EhValido { get; set; }

        [DataMember]
        public List<string> Erros { get; set; }

        [DataMember]
        public CertidaoPessoaJuridicaPoco CertidaoPessoaJuridica { get; set; }

        [DataMember]
        public CertidaoPessoaFisicaPoco CertidaoPessoaFisica { get; set; }
    }
}