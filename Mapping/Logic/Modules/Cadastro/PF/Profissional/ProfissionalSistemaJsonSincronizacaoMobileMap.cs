namespace Mapping.Logic.Modules.Cadastro.PF.Profissional
{
    using Domain.Logic.Entities.Cadastro.PF.Profissional.SincronizacaoMobile;
    using System.Data.Entity.ModelConfiguration;

    public class ProfissionalSistemaJsonSincronizacaoMobileMap
    {
        public ProfissionalSistemaJsonSincronizacaoMobileMap(EntityTypeConfiguration<ProfissionalSistemaJsonSincronizacaoMobile> configuration)
        {
            configuration.HasKey(z => z.ProfissionalSistemaJsonSincronizacaoMobileID);
            configuration.ToTable("ProfissionalSistemaJsonSincronizacaoMobile", "dbo");
        }
    }
}