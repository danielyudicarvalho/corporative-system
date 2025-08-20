namespace Mapping.Logic.Modules.DepartamentoAssessoriaTecnica
{
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class AprovacaoAdReferendumMap : EntityTypeConfiguration<AprovacaoAdReferendum>
    {
        public AprovacaoAdReferendumMap()
        {
            // Primary Key
            HasKey(t => t.AprovacaoAdReferendumID);

            // Properties            
            Property(t => t.Motivo).IsOptional().HasMaxLength(500);
            Property(t => t.PessoaAreaIDNovoRelator).IsOptional();

            // Table & Column Mappings
            ToTable("AprovacaoAdReferendum", "dbo");
            Property(t => t.AprovacaoAdReferendumID).HasColumnName("AprovacaoAdReferendumID");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.Motivo).HasColumnName("Motivo");
            Property(t => t.PessoaAreaIDNovoRelator).HasColumnName("PessoaAreaIDNovoRelator");            

            // Relationships
            HasOptional(t => t.NovoRelator).WithMany().HasForeignKey(t => t.PessoaAreaIDNovoRelator);
        }
    }
}
