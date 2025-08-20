using System.Runtime.Serialization;

namespace Wcf.DataContract.Fiscalizacao.Ficha
{
    [DataContract]
    public class ArtRrtAtividadeResponsavelFichaVisitaMobile
    {
        [DataMember]
        public int AtividadeResponsavelFichaVisitaID {get;set;}

        [DataMember]
        public int ArtID {get;set;}

        [DataMember]
        public string NumeroArtRrt {get;set;}
       
    }
}