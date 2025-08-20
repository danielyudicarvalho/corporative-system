using System;
using System.Runtime.Serialization;

namespace Wcf.DataContract.ConfeaService.Api
{
    [DataContract]
    public class Parcelamento
    {
        [DataMember]
        public string idParcAnuidade { get; set; }
        [DataMember]
        public string prfCadCodRnp { get; set; }
        [DataMember]
        public int anoPag { get; set; }
        [DataMember]
        public int nroPar { get; set; }
        [DataMember]
        public string nroBoleto { get; set; }
        [DataMember]
        public decimal valor { get; set; }
        [DataMember]
        public DateTime? dtaPag { get; set; }
        [DataMember]
        public string sisUsuLgn { get; set; }
        [DataMember]
        public int? controleLog { get; set; }
        [DataMember]
        public string fkIdPrfAnuidade { get; set; }
    }
}