namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using System.Data.Entity.ModelConfiguration;

    public class VotacaoConselheiroFederalMap : EntityTypeConfiguration<VotacaoConselheiroFederal>
    {
        public VotacaoConselheiroFederalMap()
        {
            // Primary Key
            HasKey(t => t.VotacaoConselheiroFederalID);

            // Properties

            // Table & Column Mappings
            ToTable("VotacaoConselheiroFederal");
            Property(t => t.VotacaoConselheiroFederalID).HasColumnName("VotacaoConselheiroFederalID");
            Property(t => t.ProfissionalSistemaID).HasColumnName("ProfissionalSistemaID");
            Property(t => t.DataPagamento).HasColumnName("DataPagamento");
            Property(t => t.Exercicio).HasColumnName("Exercicio");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");

            // Relationships
            HasRequired(t => t.ProfissionalSistema).WithMany().HasForeignKey(t => t.ProfissionalSistemaID);

            //Iggnore
        }
    }
}
