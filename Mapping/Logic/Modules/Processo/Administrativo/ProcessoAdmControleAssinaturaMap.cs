using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Processo.Administrativo;

namespace Mapping.Logic.Modules.Processo.Administrativo
{
    public class ProcessoAdmControleAssinaturaMap : EntityTypeConfiguration<ProcessoAdmControleAssinatura>
    {
        public ProcessoAdmControleAssinaturaMap()
        {
            HasKey(x => x.ProcessoAdmControleAssinaturaID);

            ToTable("ProcessoAdmControleAssinatura", "dbo");

            HasRequired(x => x.Documento).WithMany(x => x.Assinaturas).HasForeignKey(x => x.ProcessoAdmDocumentoID);

            HasRequired(x => x.UsuarioAssinador).WithMany(x=>x.ControleDeAssinaturas).HasForeignKey(x => x.UsuarioDeveAssinarID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasRequired(x => x.AreaCadastro).WithMany().HasForeignKey(x => x.AreaCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.Cargo).WithMany().HasForeignKey(x => x.CargoID);
        }
    }
}
