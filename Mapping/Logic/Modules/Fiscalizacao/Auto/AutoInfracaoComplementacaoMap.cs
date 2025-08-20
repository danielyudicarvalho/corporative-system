namespace Mapping.Logic.Modules.Fiscalizacao.Auto
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    public class AutoInfracaoComplementacaoMap : EntityTypeConfiguration<AutoInfracaoComplementacao>
    {
        public AutoInfracaoComplementacaoMap()
        {
            ToTable("AutoInfracaoComplementacao", "dbo");

            HasKey(x => x.AutoInfracaoComplementacaoID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.Auto).WithMany(x => x.Complementacoes).HasForeignKey(x => x.AutoInfracaoID);
            HasOptional(x => x.Art).WithMany().HasForeignKey(x => x.ArtID);
            HasOptional(x => x.Profissional).WithMany().HasForeignKey(x => x.ProfissionalPessoaID);
            HasOptional(x => x.Empresa).WithMany().HasForeignKey(x => x.EmpresaPessoaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

        }
    }
}
