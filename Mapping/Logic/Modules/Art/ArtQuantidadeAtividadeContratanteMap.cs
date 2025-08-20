namespace Mapping.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art;
    using System.Data.Entity.ModelConfiguration;

    public class ArtQuantidadeAtividadeContratanteMap : EntityTypeConfiguration<ArtQuantidadeAtividadeContratante>
    {
        public ArtQuantidadeAtividadeContratanteMap()
        {
            HasKey(t => new { t.ContratanteArtID, t.AtividadeTecnicaArtID });

            Property(t => t.Quantidade).HasPrecision(18, 4);

            ToTable("ArtQuantidadeAtividadeContratante", "dbo");

            HasRequired(x => x.AtividadeTecnicaArt).WithMany(t => t.QuantidadeContratantes).HasForeignKey(x => x.AtividadeTecnicaArtID);
            HasRequired(x => x.ContratanteArt).WithMany(x => x.QuantidadeAtividades).HasForeignKey(x => x.ContratanteArtID);
        }
    }
}