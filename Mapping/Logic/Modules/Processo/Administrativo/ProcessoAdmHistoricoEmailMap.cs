using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Processo.Administrativo;

namespace Mapping.Logic.Modules.Processo.Administrativo
{
    public class ProcessoAdmHistoricoEmailMap : EntityTypeConfiguration<ProcessoAdmHistoricoEmail>
    {
        public ProcessoAdmHistoricoEmailMap()
        {
            HasKey(x => x.ProcessoAdmHistoricoEmailID);

            ToTable("ProcessoAdmHistoricoEmail", "dbo");

            HasRequired(x => x.Historico).WithMany(x => x.HistoricoEmails).HasForeignKey(x=>x.ProcessoAdmHistoricoID);
        }
    }
}
