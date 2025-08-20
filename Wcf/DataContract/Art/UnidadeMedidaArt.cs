namespace Wcf.DataContract.Art
{
    using System.Runtime.Serialization;

    [DataContract]
    public class UnidadeMedidaArt
    {
        [DataMember]
        public int UnidadeAtividadeArtID { get; set; }

        [DataMember]
        public string Descricao { get; set; }

        [DataMember]
        public string Sigla { get; set; }
    }
}