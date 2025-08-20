namespace Mapping.Logic.Modules.Processo.Administrativo.Documento
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    public class ProcessoAdmVolumeMap : EntityTypeConfiguration<ProcessoAdmVolume>
    {
        public ProcessoAdmVolumeMap()
        {
            HasKey(x => x.ProcessoAdmVolumeID);

            ToTable("ProcessoAdmVolume", "dbo");

            HasRequired(x => x.ProcessoAdm).WithMany(x => x.Volumes).HasForeignKey(x => x.ProcessoAdministrativoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
        }
    }
}
