namespace Wcf.DataContract.ConsultaPublica
{
    using System.Runtime.Serialization;

    [DataContract]
    public class ArtPoco
    {
        [DataMember]
        public string TipoArtValorID { get; set; }

        [DataMember]
        public string Numero { get; set; }

        [DataMember]
        public string NumeroArtVinculada { get; set; }

        [DataMember]
        public string TipoVinculoParticipacaoTecnicaValorID { get; set; }

        [DataMember]
        public string TipoParticipacaoTecnicaValorID { get; set; }

        [DataMember]
        public string Observacao { get; set; }

        [DataMember]
        public bool? Lei9307 { get; set; }

        [DataMember]
        public bool? Decreto5296 { get; set; }

        [DataMember]
        public bool? PossuiContratosSubEmpreitada { get; set; }

        [DataMember]
        public string SituacaoValorID { get; set; }

        [DataMember]
        public string DataConclusao { get; set; }

        [DataMember]
        public string DataBaixa { get; set; }

        [DataMember]
        public string DataCancelamento { get; set; }

        [DataMember]
        public bool EhAposteriori { get; set; }

        [DataMember]
        public string NumeroArtSubstituida { get; set; }
    }
}