namespace Wcf.DataContract.ConsultaPublica
{
    using System.Runtime.Serialization;

    [DataContract]
    public class CnaePoco
    {
        [DataMember]
        public string Classe { get; set; }

        [DataMember]
        public string Denominacao { get; set; }
    }
}