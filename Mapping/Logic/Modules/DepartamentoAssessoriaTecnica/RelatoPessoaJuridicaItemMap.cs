namespace Mapping.Logic.Modules.DepartamentoAssessoriaTecnica
{
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class RelatoPessoaJuridicaItemMap : EntityTypeConfiguration<RelatoPessoaJuridicaItem>
    {
        public RelatoPessoaJuridicaItemMap()
        {
            // Primary Key
            HasKey(t => t.RelatoPessoaJuridicaItemID);

            // Properties            
            Property(t => t.SituacaoValorID).IsOptional();

            // Table & Column Mappings
            ToTable("RelatoPessoaJuridicaItem", "dbo");
            Property(t => t.RelatoPessoaJuridicaItemID).HasColumnName("RelatoPessoaJuridicaItemID");
            Property(t => t.RelatoPessoaJuridicaID).HasColumnName("RelatoPessoaJuridicaID");
            Property(t => t.ResponsavelTecnicoProcessoPessoaJuridicaID).HasColumnName("ResponsavelTecnicoProcessoPessoaJuridicaID");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            // Relationships 
            HasRequired(t => t.RelatoPessoaJuridica).WithMany(t => t.Itens).HasForeignKey(t => t.RelatoPessoaJuridicaID);
            HasRequired(t => t.ResponsavelTecnicoProcessoPessoaJuridica).WithMany(t => t.Relatos).HasForeignKey(t => t.ResponsavelTecnicoProcessoPessoaJuridicaID);
        }
    }
}
