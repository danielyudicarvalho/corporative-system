namespace Mapping.Logic.Modules.DepartamentoAssessoriaTecnica
{
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.Data.Entity.ModelConfiguration;

    public class RespostaRelatoCamaraMap : EntityTypeConfiguration<RespostaRelatoCamara>
    {
        public RespostaRelatoCamaraMap()
        {
            // Primary Key
            HasKey(t => t.RespostaRelatoCamaraID);

            // Properties            
            Property(t => t.Motivo).HasMaxLength(500);

            // Table & Column Mappings
            ToTable("RespostaRelatoCamara", "dbo");
            Property(t => t.RespostaRelatoCamaraID).HasColumnName("RespostaRelatoCamaraID");
            Property(t => t.Motivo).HasColumnName("Motivo");

            // Relationships
            // Colunas não mapeadas
        }
    }
}
