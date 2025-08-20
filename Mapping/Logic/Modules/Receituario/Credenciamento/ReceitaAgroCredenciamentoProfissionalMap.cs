namespace Mapping.Logic.Modules.Receituario.Credenciamento
{
    using Domain.Logic.Entities.Receituario.Credenciamento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ReceitaAgroCredenciamentoProfissionalMap : EntityTypeConfiguration<ReceitaAgroCredenciamentoProfissional>
    {
        public ReceitaAgroCredenciamentoProfissionalMap()
        {
            HasKey(x => x.ReceitaAgroCredenciamentoProfissionalID);

            ToTable("ReceitaAgroCredenciamentoProfissional", "dbo");

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.ReceitaAgroCredenciamento).WithMany(x => x.Profissionais).HasForeignKey(x => x.ReceitaAgroCredenciamentoID);
            HasRequired(x => x.ProfissionalSistema).WithMany().HasForeignKey(x => x.ProfissionalSistemaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioCancelamento).WithMany().HasForeignKey(x => x.UsuarioCancelamentoID);
        }
    }
}