namespace Wcf.DataContract.ConsultaPublica.Certidao
{
    using System.Runtime.Serialization;

    [DataContract]
    public class CertidaoPessoaJuridicaAtividadeEconomicaPoco
    {
        [DataMember]
        public bool AtividadePrimaria { get; set; }

        [DataMember]
        public CnaePoco Cnae { get; set; }
    }
}