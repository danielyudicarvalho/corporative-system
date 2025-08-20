namespace Mapping.Logic.Modules.Reuniao.Agenda
{
    using Domain.Logic.Entities.Reuniao.Agenda;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class AgendaReuniaoMap : EntityTypeConfiguration<AgendaReuniao>
    {
        public AgendaReuniaoMap()
        {
            HasKey(x => x.AgendaReuniaoID);

            ToTable("AgendaReuniao", "dbo");

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.TipoReuniaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.FinalidadeValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasOptional(x => x.Area).WithMany(x=>x.AgendaReunioes).HasForeignKey(x => x.AreaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}