namespace Mapping.Logic.Modules.Reuniao.Agenda
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Reuniao.Agenda;
    public class AgendaReuniaoHistoricoMap : EntityTypeConfiguration<AgendaReuniaoHistorico>
    {
        public AgendaReuniaoHistoricoMap()
        {
            HasKey(x => x.AgendaReuniaoHistoricoID);
            ToTable("AgendaReuniaoHistorico", "dbo");

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.TipoReuniaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            

            HasRequired(x => x.AgendaReuniao).WithMany(t=>t.Historicos).HasForeignKey(x => x.AgendaReuniaoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
        }
    }
}
