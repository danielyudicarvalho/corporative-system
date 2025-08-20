namespace Mapping.Logic.Modules.DepartamentoAssessoriaTecnica
{
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class RelatoPessoaJuridicaMap : EntityTypeConfiguration<RelatoPessoaJuridica>
    {
        public RelatoPessoaJuridicaMap()
        {
            HasKey(t => t.RelatoID);

            Property(t => t.GrauRiscoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.RestricaoPJ).IsOptional();

            ToTable("RelatoPessoaJuridica", "dbo");
        }
    }
}