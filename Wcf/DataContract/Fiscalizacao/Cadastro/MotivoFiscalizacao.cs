using System.Runtime.Serialization;
using Domain.Logic.ConstantTypes.Fiscalizacao;

namespace Wcf.DataContract.Fiscalizacao.Cadastro
{
    [DataContract]
    public class MotivoFiscalizacao
    {
        [DataMember]
        public int MotivoFiscalizacaoID { get; set; }

        [DataMember]
        public string Descricao { get; set; }

        [DataMember]
        public ETipoMotivoFiscalizacao? TipoMotivoFiscalizacaoValorID { get; set; }
    }
}