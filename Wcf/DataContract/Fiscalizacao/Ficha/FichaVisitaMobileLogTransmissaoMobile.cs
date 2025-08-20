namespace Wcf.DataContract.Fiscalizacao.Ficha
{
    using System;
    using System.Runtime.Serialization;

    [DataContract]
    public class FichaVisitaMobileLogTransmissaoMobile
    {
        [DataMember]
        public string SysKey { get; set; }
        [DataMember]
        public string IdentificacaoFichaVisita { get; set; }
        [DataMember]
        public string Dados { get; set; }
        [DataMember]
        public string Versao { get; set; }
        [DataMember]
        public DateTime Data { get; set; }
        [DataMember]
        public int UsuarioTransmissaoID { get; set; }
    }
}