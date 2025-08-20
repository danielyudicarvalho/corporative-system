namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaAutorizadorMap : EntityTypeConfiguration<DiariaAutorizador>
    {
        public DiariaAutorizadorMap()
        {
            HasKey(t => t.DiariaAutorizadorID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaAutorizador", "dbo");

            HasRequired(t => t.Cargo).WithMany(t => t.AutorizadoresDiarias).HasForeignKey(t => t.CargoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}