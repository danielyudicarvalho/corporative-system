namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class AtividadeArtGaleraMap : EntityTypeConfiguration<ArtAtividadeSistemaLegado>
    {
        public AtividadeArtGaleraMap()
        {
            HasKey(t => t.AtividadeArtID);

            Property(t => t.AtividadeArtID).HasColumnName("sequencial");
            Property(t => t.ArtID).HasColumnName("codpri");
            Property(t => t.Nivel).HasColumnName("nivel");
            Property(t => t.Atividade).HasColumnName("atividade");
            Property(t => t.Codigo).HasColumnName("codigo").HasMaxLength(5);
            Property(t => t.Quantidade).HasColumnName("qt");
            Property(t => t.Unidade).HasColumnName("un");
            Property(t => t.GapAtividade2).HasColumnName("gap_atividade2");
            Property(t => t.GapNumeroArt).HasColumnName("gap_nroart");

            ToTable("art_projetos");

            HasRequired(t => t.Art).WithMany(t => t.Atividades).HasForeignKey(t => t.ArtID);
            HasRequired(t => t.AtividadeArt).WithMany().HasForeignKey(t => t.Atividade);
            HasRequired(t => t.NivelArt).WithMany().HasForeignKey(t => t.Nivel);
            HasRequired(t => t.UnidadeMedida).WithMany().HasForeignKey(t => t.Unidade);
            HasRequired(t => t.Classificacao).WithMany().HasForeignKey(t => t.Codigo);
            HasRequired(t => t.ClassificacaoArtWeb).WithMany().HasForeignKey(t => t.Codigo);
        }
    }
}