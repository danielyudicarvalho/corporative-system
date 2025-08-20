namespace Mapping.Logic.Modules.Atendimento
{
    using Domain.Logic.Entities.Atendimento;
    using System.Data.Entity.ModelConfiguration;

    public class ProcessoPessoaFisicaMap : EntityTypeConfiguration<ProcessoPessoaFisica>
    {
        public ProcessoPessoaFisicaMap()
        {
            // Primary Key
            HasKey(t => t.ProcessoID);

            // Properties            
            Property(t => t.RegistroNacionalProfissional).IsOptional().HasMaxLength(20);

            // Table & Column Mappings
            ToTable("ProcessoPessoaFisica", "dbo");
            Property(t => t.ProcessoID).HasColumnName("ProcessoID");
            Property(t => t.RegistroNacionalProfissional).HasColumnName("RegistroNacionalProfissional");
            Property(t => t.EhSecai).HasColumnName("EhSecai");

            // Relationships          
        }
    }
}
