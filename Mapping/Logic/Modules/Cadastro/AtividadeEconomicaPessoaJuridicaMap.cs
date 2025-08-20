namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro.PJ;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class AtividadeEconomicaPessoaJuridicaMap : EntityTypeConfiguration<AtividadeEconomicaPessoaJuridica>
    {
        public AtividadeEconomicaPessoaJuridicaMap()
        {
            HasKey(t => t.AtividadeEconomicaPessoaJuridicaID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("AtividadeEconomicaPessoaJuridica", "dbo");

            HasRequired(x => x.Pessoa).WithMany(x => x.AtividadesEconomicas).HasForeignKey(x => x.PessoaJuridicaID);
            HasRequired(x => x.Cnae).WithMany().HasForeignKey(x => x.CnaeID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);

            Ignore(x => x.CnaeNome);
        }
    }
}