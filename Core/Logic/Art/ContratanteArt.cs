using System.Collections.Generic;

namespace Core.Logic.Art
{
    using ConstantTypes;

    public class ContratanteArt
    {
        public ContratanteArt()
        {
            QuantidadeAtividades = new List<ArtQuantidadeAtividadeContratante>();
        }

        public int ContratanteArtID { get; set; }
        public int ArtID { get; set; }
        public string NomeContratante { get; set; }
        public string CpfCnpjContratante { get; set; }
        public ETipoContratante TipoContratanteValorID { get; set; }
        public int EnderecoArtID { get; set; }
        public int? Ordem { get; set; }

        public virtual Art Art { get; set; }
        public virtual ObraServicoArt ObraServicoArt { get; set; }
        public virtual ObraServicoArtMultiplaMensal ObraServicoArtMultiplaMensal { get; set; }
        public virtual VinculoContratual VinculoContratual { get; set; }
        public virtual EnderecoArt EnderecoArt { get; set; }
        public virtual ICollection<ArtQuantidadeAtividadeContratante>  QuantidadeAtividades { get; set; } 
    }
}
