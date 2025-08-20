using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Processo.Administrativo.Relacionado;

namespace Mapping.Logic.Modules.Processo.Administrativo
{
    public class ProcessoAdmRelacionadoMap : EntityTypeConfiguration<ProcessoAdmRelacionado>
    {
        public ProcessoAdmRelacionadoMap()
        {
            HasKey(x => x.ProcessoAdmRelacionadoID);

            ToTable("ProcessoAdmRelacionado", "dbo");

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(p => p.ProcessoAdministrativo).WithMany(p => p.ProcessosOrigemRelacionados)
                .HasForeignKey(p => p.ProcessoAdministrativoID);

            HasRequired(p => p.ProcessoAdministrativoRelacionado).WithMany(p=>p.ProcessosDestinoRelacionados)
                .HasForeignKey(p => p.ProcessoAdministrativoRelacionadoID);

            HasRequired(p => p.AreaCadastro).WithMany()
                .HasForeignKey(p => p.AreaCadastroID);

            HasRequired(p => p.UsuarioCadastro).WithMany()
                .HasForeignKey(p => p.UsuarioCadastroID);

            HasOptional(p => p.UsuarioAtualizacao).WithMany()
                .HasForeignKey(p => p.UsuarioAtualizacaoID);

        }
    }
}
