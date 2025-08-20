namespace Wcf.DataContract.Mobile.Poco
{
    using Architecture;
    using System;
    using System.Runtime.Serialization;

    [Serializable, DataContract]
    public class ArtRaPoco : RetornoBase
    {
        [DataMember(Name = "codigo")]
        public int codigo { get; set; }
        [DataMember(Name = "numero")]
        public string numero { get; set; }
        [DataMember(Name = "data")]
        public DateTime? data { get; set; }
        public int sitatual { get; set; }
        [DataMember(Name = "tipoart")]
        public int tipoart { get; set; }
        [DataMember(Name = "codigo_p")]
        public int codigo_p { get; set; }
        [DataMember(Name = "titulo")]
        public int titulo { get; set; }
        [DataMember(Name = "codigo_e")]
        public int codigo_e { get; set; }
        [DataMember(Name = "contratante")]
        public string contratante { get; set; }
        [DataMember(Name = "cpfcnpj_cont")]
        public string cpfcnpj_cont { get; set; }
        [DataMember(Name = "end_cont")]
        public string end_cont { get; set; }
        [DataMember(Name = "bairro_cont")]
        public string bairro_cont { get; set; }
        [DataMember(Name = "cid_cont")]
        public int cid_cont { get; set; }
        [DataMember(Name = "cep_cont")]
        public string cep_cont { get; set; }
        [DataMember(Name = "fone_cont")]
        public string fone_cont { get; set; }
        [DataMember(Name = "proprietario")]
        public string proprietario { get; set; }
        [DataMember(Name = "endereco_obra_serv")]
        public string endereco_obra_serv { get; set; }
        [DataMember(Name = "bairro_obra_serv")]
        public string bairro_obra_serv { get; set; }
        [DataMember(Name = "cidade_obra_serv")]
        public int cidade_obra_serv { get; set; }
        [DataMember(Name = "valor_obra_serv")]
        public decimal valor_obra_serv { get; set; }
        [DataMember(Name = "valor_taxa")]
        public decimal valor_taxa { get; set; }
        [DataMember(Name = "resumo")]
        public string resumo { get; set; }
        [DataMember(Name = "data_cadastro")]
        public DateTime data_cadastro { get; set; }
    }
}
