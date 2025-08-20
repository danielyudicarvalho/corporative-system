namespace Mapping.Logic.Modules.DepartamentoAssessoriaTecnica
{
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class RelatoPessoaFisicaItemMap : EntityTypeConfiguration<RelatoPessoaFisicaItem>
    {
        public RelatoPessoaFisicaItemMap()
        {
            HasKey(t => t.RelatoPessoaFisicaItemID);
         
            Property(t => t.NumeroArt).IsOptional().HasMaxLength(21);
            Property(t => t.Restricao).IsOptional();
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.MotivoIndeferimentoValorID).HasColumnName("MotivoIndeferimentoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.MotivoCancelamentoValorID).HasColumnName("MotivoCancelamentoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("RelatoPessoaFisicaItem", "dbo");

            HasRequired(t => t.RelatoPessoaFisica).WithMany(t => t.Itens).HasForeignKey(t => t.RelatoPessoaFisicaID);
            HasOptional(t => t.ProcessoPFExclusaoResponsabilidade).WithMany().HasForeignKey(t => t.ProcessoPFExclusaoResponsabilidadeID);
        }
    }
}