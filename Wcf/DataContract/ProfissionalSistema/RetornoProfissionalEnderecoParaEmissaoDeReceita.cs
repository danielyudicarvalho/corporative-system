namespace Wcf.DataContract.ProfissionalSistema
{
    using System.Runtime.Serialization;

    [DataContract]
    public class RetornoProfissionalEnderecoParaEmissaoDeReceita
    {
        [DataMember]
        public int TipoEnderecoID { get; set; }
        [DataMember]
        public string Tipo { get; set; }
        [DataMember]
        public string Cep { get; set; }
        [DataMember]
        public string Logradouro { get; set; }
        [DataMember]
        public string Numero { get; set; }
        [DataMember]
        public string Bairro { get; set; }
        [DataMember]
        public string Municipio { get; set; }
        [DataMember]
        public int MunicipioIBGE { get; set; }
    }
}