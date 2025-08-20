

using System.Runtime.Serialization;

namespace Wcf.DataContract.Fiscalizacao.Cadastro
{
    [DataContract]
    public class FaseExecucaoFiscalizacao
    {
        [DataMember]
        public int FaseExecucaoFiscalizacaoID { get; set; }
        [DataMember]
        public string Descricao { get; set; }
    }
}