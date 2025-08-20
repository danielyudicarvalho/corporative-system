namespace Mapping.Logic.Modules.DepartamentoAssessoriaTecnica
{
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.Data.Entity.ModelConfiguration;
    using System.ComponentModel.DataAnnotations.Schema;

    public class RelatoPessoaFisicaMap : EntityTypeConfiguration<RelatoPessoaFisica>
    {
        public RelatoPessoaFisicaMap()
        {
            // Primary Key
            HasKey(t => t.RelatoID);

            // Properties
            Property(t => t.Atribuicao).IsOptional();
            Property(t => t.Restricao).IsOptional();
            Property(t => t.DataInicioDesconto).IsOptional();
            Property(t => t.PossuiGeorreferenciamento).IsRequired();

            // Table & Column Mappings
            ToTable("RelatoPessoaFisica", "dbo");
            Property(t => t.RelatoID).HasColumnName("RelatoID");
            Property(t => t.DataInicioDesconto).HasColumnName("DataInicioDesconto");
            Property(t => t.PossuiGeorreferenciamento).HasColumnName("PossuiGeorreferenciamento");
            Property(t => t.Restricao).HasColumnName("Restricao");
            Property(t => t.TipoRegistroPessoaFisicaValorID).HasColumnName("TipoRegistroPessoaFisicaValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.Atribuicao).HasColumnName("Atribuicao");

            // Relationships
        }
    }
}
