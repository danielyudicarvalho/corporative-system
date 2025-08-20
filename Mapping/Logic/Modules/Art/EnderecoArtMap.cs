namespace Mapping.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art;
    using System.Data.Entity.ModelConfiguration;

    public class EnderecoArtMap : EntityTypeConfiguration<EnderecoArt>
    {
        public EnderecoArtMap()
        {
            HasKey(t => t.EnderecoArtID);

            Property(t => t.Logradouro).IsRequired().HasMaxLength(100);
            Property(t => t.Numero).IsRequired().HasMaxLength(20);
            Property(t => t.Cep).HasMaxLength(8);
            Property(t => t.Bairro).IsRequired().HasMaxLength(250);
            Property(t => t.Complemento).HasMaxLength(100);
            Property(t => t.PaisID).IsRequired();
            Property(t => t.Cidade).HasMaxLength(100);
            Property(t => t.Estado).HasMaxLength(100);

            ToTable("EnderecoArt", "dbo");

            HasOptional(x => x.Municipio).WithMany().HasForeignKey(x => x.MunicipioID);
            HasOptional(t => t.CoordenadaGeografica).WithMany().HasForeignKey(d => d.CoordenadaGeograficaID);
        }
    }
}