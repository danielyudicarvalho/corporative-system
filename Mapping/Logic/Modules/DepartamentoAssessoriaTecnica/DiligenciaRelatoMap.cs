namespace Mapping.Logic.Modules.DepartamentoAssessoriaTecnica
{
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.Data.Entity.ModelConfiguration;

    public class DiligenciaRelatoMap : EntityTypeConfiguration<DiligenciaRelato>
    {
        public DiligenciaRelatoMap()
        {
            // Primary Key
            HasKey(t => t.DiligenciaRelatoID);

            // Properties            
            Property(t => t.Motivo).IsRequired();
            Property(t => t.Resposta).IsOptional();

            // Table & Column Mappings
            ToTable("DiligenciaRelato", "dbo");
            Property(t => t.DiligenciaRelatoID).HasColumnName("DiligenciaRelatoID");
            Property(t => t.Motivo).HasColumnName("Motivo");
            Property(t => t.AreaDiligenciaID).HasColumnName("AreaDiligenciaID");
            Property(t => t.Resposta).HasColumnName("Resposta");

            // Relationships
            HasOptional(t => t.AreaDiligencia).WithMany(x => x.Diligencias).HasForeignKey(t => t.AreaDiligenciaID);

            // Colunas não mapeadas
            Ignore(x => x.Anexos);
        }
    }
}
