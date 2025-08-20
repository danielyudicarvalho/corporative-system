namespace Wcf.DataContract.Cadastro.Municipio
{
    using System.Runtime.Serialization;

    [DataContract]
    public class MunicipioMobile
    {
        [DataMember]
        public int MunicipioID { get; set; }

        [DataMember]
        public int UnidadeFederativaID { get; set; }

        [DataMember]
        public int MunicipioIBGE { get; set; }

        [DataMember]
        public string Nome { get; set; }

        [DataMember]
        public string Descricao { get; protected set; }
    }
}