namespace Mapping.Logic.Modules.Autenticacao
{
    using Domain.Logic.Entities.Autenticacao;
    using System.Data.Entity.ModelConfiguration;

    public class ModuloMap : EntityTypeConfiguration<Modulo>
    {
        public ModuloMap()
        {
            HasKey(t => t.ModuloID);

            Property(t => t.Descricao).IsRequired().HasMaxLength(50);

            ToTable("Modulo", "dbo");
        }
    }
}