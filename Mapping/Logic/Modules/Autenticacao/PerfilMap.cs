namespace Mapping.Logic.Modules.Autenticacao
{
    using Domain.Logic.Entities.Autenticacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class PerfilMap : EntityTypeConfiguration<Perfil>
    {
        public PerfilMap()
        {
            HasKey(t => t.PerfilID);

            Property(t => t.Nome).IsRequired().HasMaxLength(60);
            Property(t => t.SituacaoID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("Perfil", "dbo");

            HasMany(t => t.ModulosAcessoRapido).WithMany().Map(m =>
            {
                m.ToTable("PerfilModuloAcessoRapido");
                m.MapLeftKey("PerfilID");
                m.MapRightKey("ModuloID");
            });
        }
    }
}