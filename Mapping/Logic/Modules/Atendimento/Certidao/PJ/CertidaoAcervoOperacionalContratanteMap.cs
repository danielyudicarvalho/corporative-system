using Domain.Logic.Entities.Atendimento.Certidao.PJ.CAO;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Atendimento.Certidao.PJ
{
    public class CertidaoAcervoOperacionalContratanteMap : EntityTypeConfiguration<CertidaoAcervoOperacionalContratante>
    {
        public CertidaoAcervoOperacionalContratanteMap()
        {
            HasKey(x => x.CertidaoAcervoOperacionalContratanteID);
            ToTable("CertidaoAcervoOperacionalContratante", "dbo");


            HasRequired(t => t.CertidaoAcervoOperacional).WithMany(t => t.Contratantes).HasForeignKey(x => x.CertidaoAcervoOperacionalID);
            HasRequired(t => t.ContratanteArt).WithMany().HasForeignKey(x => x.ContratanteArtID);
        }
    }
}
