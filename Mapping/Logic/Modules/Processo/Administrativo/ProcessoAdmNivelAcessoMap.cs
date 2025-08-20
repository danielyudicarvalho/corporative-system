namespace Mapping.Logic.Modules.Processo.Administrativo
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Processo.Administrativo;

    public class ProcessoAdmNivelAcessoMap : EntityTypeConfiguration<ProcessoAdmNivelAcesso>
    {
        public ProcessoAdmNivelAcessoMap()
        {
            HasKey(x => x.ProcessoAdmNivelAcessoID);

            Property(x => x.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ProcessoAdmNivelAcesso", "dbo");

            HasRequired(x => x.ProcessoAdministrativo).WithMany(x => x.NivelAcessos).HasForeignKey(x => x.ProcessoAdministrativoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasRequired(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}
