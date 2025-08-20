namespace Wcf.DataContract.ProfissionalSistema
{
    using System.Runtime.Serialization;

    [DataContract]
    public class RetornoProfissionalTelefoneParaEmissaoDeReceita
    {
        [DataMember]
        public int TipoTelefoneID { get; set; }
        [DataMember]
        public string Tipo { get; set; }
        [DataMember]
        public int DDD { get; set; }
        [DataMember]
        public string Numero { get; set; }
    }
}