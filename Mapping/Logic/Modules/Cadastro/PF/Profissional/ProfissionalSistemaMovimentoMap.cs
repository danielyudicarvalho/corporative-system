namespace Mapping.Logic.Modules.Cadastro.PF.Profissional
{
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProfissionalSistemaMovimentoMap : EntityTypeConfiguration<ProfissionalSistemaMovimento>
    {
        public ProfissionalSistemaMovimentoMap()
        {
            // Primary Key
            HasKey(t => t.ProfissionalSistemaMovimentoID);

            //Propertis
            Property(t => t.NumeroRegistro).IsOptional().HasMaxLength(20);
            Property(t => t.NumeroVisto).IsOptional().HasMaxLength(20);
            Property(t => t.RegistroNacionalProfissional).IsOptional().HasMaxLength(20);
            Property(t => t.SituacaoProfissionalValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.MotivoSituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoDataDeDescontoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UFRegistroID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            // Table & Column Mappings
            ToTable("ProfissionalSistemaMovimento");

            // Relationships
            HasRequired(x => x.Profissional).WithMany(x => x.Movimentos).HasForeignKey(x => x.PessoaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
        }
    }
}