namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using System.Data.Entity.ModelConfiguration;
    using System.ComponentModel.DataAnnotations.Schema;

    public class MunicipioAgrupadorMap : EntityTypeConfiguration<MunicipioAgrupador>
    {
        public MunicipioAgrupadorMap()
        {
            // Primary Key
            HasKey(t => new { t.MunicipioAgrupadorID, t.MunicipioAgrupadoID, t.SituacaoValorID });

            // Properties

            // Table & Column Mappings
            ToTable("MunicipioAgrupador");
            Property(t => t.MunicipioAgrupadorID).HasColumnName("MunicipioAgrupadorID");
            Property(t => t.MunicipioAgrupadoID).HasColumnName("MunicipioAgrupadoID");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            // Relationships
            HasRequired(t => t.Municipio).WithMany(t => t.LocaisVotacao).HasForeignKey(d => d.MunicipioAgrupadoID);
        }
    }
}
