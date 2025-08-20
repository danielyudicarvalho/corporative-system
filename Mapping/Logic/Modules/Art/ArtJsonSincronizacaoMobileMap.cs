namespace Mapping.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art.SincronizacaoMobile;
    using System.Data.Entity.ModelConfiguration;

    public class ArtJsonSincronizacaoMobileMap
    {
        public ArtJsonSincronizacaoMobileMap(EntityTypeConfiguration<ArtJsonSincronizacaoMobile> configuration)
        {
            configuration.HasKey(z => z.ArtJsonSincronizacaoMobileID);
            configuration.ToTable("ArtJsonSincronizacaoMobile", "dbo");
        }
    }
}