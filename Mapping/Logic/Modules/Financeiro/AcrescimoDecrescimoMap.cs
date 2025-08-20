namespace Mapping.Logic.Modules.Financeiro
{
    using Domain.Logic.Entities.Financeiro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class AcrescimoDecrescimoMap : EntityTypeConfiguration<AcrescimoDecrescimo>
    {
        public AcrescimoDecrescimoMap()
        {
            // Primary Key
            HasKey(t => t.AcrescimoDecrescimoID);

            Property(t => t.AcrescimoDecrescimoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("AcrescimoDecrescimo", "dbo");

            HasRequired(x => x.CriterioCobranca).WithMany(x => x.AcrescimosDecrescimos).HasForeignKey(x => x.CriterioCobrancaID);
            HasOptional(x => x.NaturezaFinanceira).WithMany().HasForeignKey(x => x.NaturezaFinanceiraID);
            HasOptional(x => x.Criterio).WithMany().HasForeignKey(x => x.CriterioID);
        }
    }
}