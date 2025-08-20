namespace Mapping.Logic.Modules.Atendimento
{
    using Domain.Logic.Entities.Atendimento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProcessoMap : EntityTypeConfiguration<Processo>
    {
        public ProcessoMap()
        {
            // Primary Key
            HasKey(t => t.ProcessoID);

            // Properties
            Property(t => t.SituacaoValorID).IsRequired();
            Property(t => t.UsuarioCadastroID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();
            Property(t => t.NumeroRegistro).IsOptional().HasMaxLength(20);

            // Table & Column Mappings
            ToTable("Processo", "dbo");

            Property(t => t.ProcessoID).HasColumnName("ProcessoID");
            Property(t => t.SituacaoVotoValorID).HasColumnName("SituacaoVotoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.NumeroRegistro).HasColumnName("NumeroRegistro");
            Property(t => t.UFRegistroID).HasColumnName("UFRegistroID");

            // Relationships
            HasRequired(t => t.Solicitacao).WithOptional(t => t.Processo);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.ProcessoAdministrativo).WithMany().HasForeignKey(x => x.ProcessoAdministrativoID);

            //Ignore
            Ignore(x => x.SituacaoHistoricoRelatoValorID);
        }
    }
}
