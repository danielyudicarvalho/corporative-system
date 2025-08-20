namespace Mapping.Logic.Modules.Administracao
{
    using Domain.Logic.Entities.Administracao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class CargoMap : EntityTypeConfiguration<Cargo>
    {
        public CargoMap()
        {
            HasKey(t => t.CargoID);

            Property(t => t.Nome).IsRequired().HasMaxLength(155);
            Property(t => t.NomeFeminino).IsRequired().HasMaxLength(155);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("Cargo", "dbo");

            HasMany(t => t.TiposConselho).WithMany().Map(m =>
            {
                m.ToTable("CargoTipoConselho");
                m.MapLeftKey("CargoID");
                m.MapRightKey("TipoConselhoValorID");
            });
        }
    }
}