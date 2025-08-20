using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Wcf.DataContract.ConfeaService.Api
{
    [DataContract]
    public class Anuidade
    {

        [DataMember]
        public string prfCadCodRnp { get; set; }
        [DataMember]
        public int anoPag { get; set; }
        [DataMember]
        public string tpoSit { get; set; }
        [DataMember]
        public string creCadCod { get; set; }
        [DataMember]
        public string sisUsuLgn { get; set; }
        [DataMember]
        public int? qtdParcelas { get; set; }
        [DataMember]
        public decimal? valor { get; set; }
        [DataMember]
        public decimal? valorRecebido { get; set; }
        [DataMember]
        public DateTime? dtaPag { get; set; }
        [DataMember]
        public string nroBoleto { get; set; }
        [DataMember]
        public string dscObservacao { get; set; }
        [DataMember]
        public List<Parcelamento> parcelamentos { get; set; } = new List<Parcelamento>();
    }
}