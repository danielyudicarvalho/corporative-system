namespace Mapping.Logic.Modules.DepartamentoAssessoriaTecnica
{
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class RelatoMap : EntityTypeConfiguration<Relato>
    {
        public RelatoMap()
        {
            HasKey(t => t.RelatoID);

            Property(t => t.SituacaoRelatoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("Relato", "dbo");
            Property(t => t.SituacaoRelatoValorID).HasColumnName("SituacaoRelatoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(t => t.PessoaArea).WithMany(t => t.Relatos).HasForeignKey(t => t.PessoaAreaID);
            HasOptional(t => t.RelatoPessoaFisica).WithRequired(t => t.Relato);
            HasOptional(t => t.RelatoPessoaJuridica).WithRequired(t => t.Relato);
            HasOptional(t => t.ConselheiroRelator).WithMany().HasForeignKey(x=>x.ProfissionalSistemaConselheiroRelatorID);
            HasOptional(t => t.AprovadorDelegacaoCompetneciaPessoaArea).WithMany().HasForeignKey(x => x.PessoaAreaAprovadorDelegacaoCompetenciaID);
        }
    }
}