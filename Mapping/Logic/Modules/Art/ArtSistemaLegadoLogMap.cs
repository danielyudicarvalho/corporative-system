namespace Mapping.Logic.Modules.Art
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class ArtSistemaLegadoLogMap : EntityTypeConfiguration<ArtSistemaLegadoLog>
    {
        public ArtSistemaLegadoLogMap()
        {
            HasKey(t => t.ArtSistemaLegadoLogID);

            Property(t => t.CpfProfissional).IsRequired().HasMaxLength(11);
            Property(t => t.Acao).IsRequired().HasMaxLength(10);
            Property(t => t.NumeroART).IsRequired().HasMaxLength(30);
            Property(t => t.JsonOriginal).IsRequired();

            ToTable("ArtSistemaLegadoLog", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
        }
    }
}