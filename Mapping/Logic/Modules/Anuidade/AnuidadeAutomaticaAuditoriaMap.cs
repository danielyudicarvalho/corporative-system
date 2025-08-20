using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Anuidade;

namespace Mapping.Logic.Modules.Anuidade
{
    public class AnuidadeAutomaticaAuditoriaMap : EntityTypeConfiguration<AnuidadeAutomaticaAuditoria>
    {
        public AnuidadeAutomaticaAuditoriaMap()
        {
            HasKey(t => t.AnuidadeAutomaticaAuditoriaID);

            Property(t => t.Mensagem).IsRequired().HasMaxLength(300);
            Property(t => t.TipoMensagem).IsRequired().HasMaxLength(20);

            ToTable("AnuidadeAutomaticaAuditoria", "dbo");

            HasRequired(x => x.Pessoa).WithMany(x => x.LogsGeracaoAnuidade).HasForeignKey(x => x.PessoaID);
        }
    }
}