using System.Runtime.Serialization;

namespace Wcf.DataContract.Fiscalizacao.Ficha
{
    [DataContract]
    public class IrregularidadeAtividadeResponsavelFichaVisitaMobile
    {
        [DataMember]
        public int IrregularidadeAtividadeID {get;set;}
        [DataMember]
        public int IrregularidadeFiscalizadaID {get;set;}
        [DataMember]
        public int AtividadeResponsavelFichaVisitaID {get;set;}
    }
}