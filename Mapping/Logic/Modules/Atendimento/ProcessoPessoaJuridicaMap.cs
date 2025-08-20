namespace Mapping.Logic.Modules.Atendimento
{
    using Domain.Logic.Entities.Atendimento;
    using System.Data.Entity.ModelConfiguration;

    public class ProcessoPessoaJuridicaMap : EntityTypeConfiguration<ProcessoPessoaJuridica>
    {
        public ProcessoPessoaJuridicaMap()
        {
            // Primary Key
            HasKey(t => t.ProcessoID);

            // Properties            

            // Table & Column Mappings
            ToTable("ProcessoPessoaJuridica", "dbo");
            Property(t => t.ProcessoID).HasColumnName("ProcessoID");
            Property(t => t.DataValidadeVisto).HasColumnName("DataValidadeVisto");
            Property(t => t.Restricao).HasColumnName("Restricao");

            // Relationships          
        }
    }
}
