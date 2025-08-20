namespace Mapping.Logic.Modules.DepartamentoAssessoriaTecnica
{
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class AreaDiligenciaMap : EntityTypeConfiguration<AreaDiligencia>
    {
        public AreaDiligenciaMap()
        {
            // Primary Key
            HasKey(t => t.AreaDiligenciaID);

            // Properties

            // Table & Column Mappings
            ToTable("AreaDiligencia", "dbo");
            Property(t => t.AreaDiligenciaID).HasColumnName("AreaDiligenciaID");
            Property(t => t.AreaID).HasColumnName("AreaID");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");

            // Relationships
            HasRequired(x => x.Area).WithMany().HasForeignKey(x => x.AreaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}
