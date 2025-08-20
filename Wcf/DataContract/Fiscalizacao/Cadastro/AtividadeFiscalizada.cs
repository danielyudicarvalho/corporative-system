using System.Runtime.Serialization;

namespace Wcf.DataContract.Fiscalizacao.Cadastro
{
    [DataContract]
    public class AtividadeFiscalizada
    {
        [DataMember]
        public int AtividadeFiscalizadaID { get; set; }

        [DataMember]
        public string Descricao { get; set; }
    }
}