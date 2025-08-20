using System.Collections.Generic;
using Domain.Logic.ConstantTypes;

namespace Domain.Logic.Entities.Art.Poco.Mobile
{
    public class ContratanteArtMobile
    {
        public int ContratanteArtID { get; set; }
        public int ArtID { get; set; }
        public string NomeContratante { get; set; }
        public string CpfCnpjContratante { get; set; }
        public ETipoContratante TipoContratanteValorID { get; set; }
        public List<EnderecoArtMobile> EnderecosObra { get; set; }
    }
}