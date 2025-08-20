namespace Mapping.Logic.Modules.Administracao
{
    using Domain.Logic.Entities.Administracao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class PainelControleWbsMap : EntityTypeConfiguration<PainelControleWbs>
    {
        public PainelControleWbsMap()
        {
            HasKey(t => t.PainelControleWbsID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("PainelControleWbs", "dbo");
        }
    }
}