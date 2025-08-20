using System.Runtime.Serialization;

namespace Wcf.DataContract.Fiscalizacao.Ficha
{
    [DataContract]
    public class AnexoFichaVisitaMobile
    {
        [DataMember]
        public string SysKey { get; set; }

        [DataMember]
        public int UsuarioID { get; set; }

        [DataMember]
        public string NomeUsuario { get; set; }

        [DataMember]
        public string IdentificacaoFichaVisita { get; set; }

        [DataMember]
        public string NomeArquivo { get; set; }

        [DataMember]
        public string Arquivo { get; set; }

    }
}