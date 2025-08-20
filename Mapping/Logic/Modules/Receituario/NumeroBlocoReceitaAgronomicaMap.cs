namespace Mapping.Logic.Modules.Receituario
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Receituario;

    public class NumeroBlocoReceitaAgronomicaMap : EntityTypeConfiguration<NumeroBlocoReceitaAgronomica>
    {
        public NumeroBlocoReceitaAgronomicaMap()
        {
            HasKey(t => new { t.BlocoReceitaAgronomicaID, t.NumeroReceita });

            // Properties       
            Property(t => t.NumeroReceita).HasMaxLength(14);

            // Table & Column Mappings
            ToTable("NumeroBlocoReceitaAgronomica");
            Property(t => t.BlocoReceitaAgronomicaID).HasColumnName("BlocoReceitaAgronomicaID");
            Property(t => t.NumeroReceita).HasColumnName("NumeroReceita");

            HasRequired(t => t.BlocoReceitaAgronomica).WithMany(t => t.Numeros).HasForeignKey(t => t.BlocoReceitaAgronomicaID);
        }
    }
}
