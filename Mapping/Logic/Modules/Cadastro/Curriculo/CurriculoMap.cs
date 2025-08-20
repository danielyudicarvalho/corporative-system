namespace Mapping.Logic.Modules.Cadastro.Curriculo
{
    using System.Data.Entity.ModelConfiguration;
    public class CurriculoMap : EntityTypeConfiguration<Domain.Logic.Entities.Cadastro.Curriculo.Curriculo>
    {
        public CurriculoMap()
        {
            // Primary Key
            HasKey(t => t.CurriculoID);

            // Properties
            Property(t => t.ProfissionalSistemaID).IsRequired();
            Property(t => t.AutorizadoDivulgacao).IsRequired();
            Property(t => t.DataCadastro).IsRequired();

            // Table & Column Mappings
            ToTable("Curriculo");
            Property(t => t.CurriculoID).HasColumnName("CurriculoID");
            Property(t => t.ProfissionalSistemaID).HasColumnName("ProfissionalSistemaID");            
            Property(t => t.ExperienciaProfissional).HasColumnName("ExperienciaProfissional");
            Property(t => t.ApresentacaoPossiveisInteressados).HasColumnName("ApresentacaoPossiveisInteressados");
            Property(t => t.AutorizadoDivulgacao).HasColumnName("AutorizadoDivulgacao");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            
            // Relationships
            HasRequired(t => t.ProfissionalSistema).WithMany(t=>t.Curriculos).HasForeignKey(t => t.ProfissionalSistemaID);

            HasMany(t => t.Telefones).WithMany().Map(m =>
            {
                m.ToTable("TelefoneCurriculo");
                m.MapRightKey("TelefoneID");
                m.MapLeftKey("CurriculoID");
            });

            HasMany(t => t.Enderecos).WithMany(t=>t.Curriculos).Map(m =>
            {
                m.ToTable("EnderecoCurriculo");
                m.MapRightKey("EnderecoID");
                m.MapLeftKey("CurriculoID");
            });

        }
    }
}

