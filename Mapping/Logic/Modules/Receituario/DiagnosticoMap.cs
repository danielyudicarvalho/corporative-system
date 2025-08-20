
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Receituario
{
    using Domain.Logic.Entities.Receituario;

    public class DiagnosticoMap : EntityTypeConfiguration<Diagnostico>
    {
        public DiagnosticoMap()
        {
            HasKey(t => t.CodigoDiagnosticoIagroID);

            // Properties       

            Property(t => t.Nome).HasMaxLength(156);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).IsRequired();

            // Table & Column Mappings
            ToTable("Diagnostico");

            Property(t => t.CodigoDiagnosticoIagroID).HasColumnName("CodigoDiagnosticoIagroID");
            Property(t => t.Nome).HasColumnName("Nome");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");

            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);

        }
    }
}
