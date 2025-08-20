namespace Mapping.Logic.Modules.Cadastro.PF.Profissional
{
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System.Data.Entity.ModelConfiguration;

    public class ProfissionalSistemaConselheiroLicenciamentoMap : EntityTypeConfiguration<ProfissionalSistemaConselheiroLicenciamento>
    {
        public ProfissionalSistemaConselheiroLicenciamentoMap()
        {
            HasKey(x => x.ProfissionalSistemaConselheiroLicenciamentoID);

            ToTable("ProfissionalSistemaConselheiroLicenciamento", "dbo");

            HasRequired(x => x.Conselheiro).WithMany(t => t.Licenciamentos).HasForeignKey(x => x.ProfissionalSistemaConselheiroID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.LicenciamentoPai).WithMany().HasForeignKey(x => x.ProfissionalSistemaConselheiroLicenciamentoPaiID);
        }
    }
}