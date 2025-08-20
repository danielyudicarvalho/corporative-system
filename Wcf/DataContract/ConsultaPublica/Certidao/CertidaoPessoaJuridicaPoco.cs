namespace Wcf.DataContract.ConsultaPublica.Certidao
{
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    [DataContract]
    public class CertidaoPessoaJuridicaPoco
    {
        public CertidaoPessoaJuridicaPoco()
        {
            AtividadesEconomicas = new List<CertidaoPessoaJuridicaAtividadeEconomicaPoco>();
        }

        [DataMember]
        public string Numero { get; set; }

        [DataMember]
        public string TipoCertidaoPJValorID { get; set; }

        [DataMember]
        public string RazaoSocial { get; set; }

        [DataMember]
        public string Endereco { get; set; }

        [DataMember]
        public string Cep { get; set; }

        [DataMember]
        public string NaturezaJuridica { get; set; }

        [DataMember]
        public string Restricao { get; set; }

        [DataMember]
        public string ProfissionalEmOutraEmpresa { get; set; }

        [DataMember]
        public string DataValidade { get; set; }

        [DataMember]
        public string SituacaoValorID { get; set; }

        [DataMember]
        public List<CertidaoPessoaJuridicaAtividadeEconomicaPoco> AtividadesEconomicas { get; set; }
    }
}