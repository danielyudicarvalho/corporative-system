namespace Mapping.Logic.Modules.Cadastro.PF.Profissional
{
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProfissionalSistemaSituacaoConfeaMap : EntityTypeConfiguration<ProfissionalSistemaSituacaoConfea>
    {
        public ProfissionalSistemaSituacaoConfeaMap()
        {
            HasKey(x => x.ProfissionalSistemaSituacaoConfeaID);

            ToTable("ProfissionalSistemaSituacaoConfea", "dbo");

            Property(x => x.SituacaoProfissionalConfeaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            HasRequired(x => x.ProfissionalSistema).WithMany(x => x.SituacoesConfea).HasForeignKey(x => x.ProfissionalPessoaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
        }
    }
}