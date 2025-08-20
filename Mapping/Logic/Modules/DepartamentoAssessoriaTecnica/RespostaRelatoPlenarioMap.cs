namespace Mapping.Logic.Modules.DepartamentoAssessoriaTecnica
{
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.Data.Entity.ModelConfiguration;

    public class RespostaRelatoPlenarioMap : EntityTypeConfiguration<RespostaRelatoPlenario>
    {
        public RespostaRelatoPlenarioMap()
        {
            // Primary Key
            HasKey(t => t.RespostaRelatoPlenarioID);

            // Properties            
            Property(t => t.Motivo).HasMaxLength(500);

            // Table & Column Mappings
            ToTable("RespostaRelatoPlenario", "dbo");
            Property(t => t.RespostaRelatoPlenarioID).HasColumnName("RespostaRelatoPlenarioID");
            Property(t => t.Motivo).HasColumnName("Motivo");

            // Relationships
            // Colunas não mapeadas
        }
    }
}
