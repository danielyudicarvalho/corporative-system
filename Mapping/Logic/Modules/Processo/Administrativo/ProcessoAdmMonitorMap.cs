namespace Mapping.Logic.Modules.Processo.Administrativo
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Processo.Administrativo;

    public class ProcessoAdmMonitorMap : EntityTypeConfiguration<ProcessoAdmMonitor>
    {
        public ProcessoAdmMonitorMap()
        {
            HasKey(x => x.ProcessoAdmMonitorID);

            ToTable("ProcessoAdmMonitor", "dbo");

            Property(x => x.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.ProcessoAdministrativo).WithMany(x => x.Monitores).HasForeignKey(x => x.ProcessoAdministrativoID);
            HasRequired(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}
