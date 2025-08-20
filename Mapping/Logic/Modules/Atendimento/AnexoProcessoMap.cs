namespace Mapping.Logic.Modules.Atendimento
{
    using Domain.Logic.Entities.Atendimento;
    using System.Data.Entity.ModelConfiguration;

    public class AnexoProcessoMap : EntityTypeConfiguration<AnexoProcesso>
    {
        public AnexoProcessoMap()
        {
            // Primary Key
            HasKey(t => t.AnexoProcessoID);

            // Properties            
            Property(t => t.ProcessoID).IsRequired();
            Property(t => t.Descricao).HasMaxLength(2000);

            // Table & Column Mappings
            ToTable("AnexoProcesso", "dbo");

            Property(t => t.AnexoProcessoID).HasColumnName("AnexoProcessoID");
            Property(t => t.ProcessoID).HasColumnName("ProcessoID");
            Property(t => t.Descricao).HasColumnName("Descricao");

            // Relationships          
            HasRequired(t => t.Processo).WithMany(x => x.Anexos).HasForeignKey(d => d.ProcessoID);

            Ignore(x => x.Anexo);
        }
    }
}
