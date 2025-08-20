namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro.PJ;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class PessoaJuridicaMovimentoMap : EntityTypeConfiguration<PessoaJuridicaMovimento>
    {
        public PessoaJuridicaMovimentoMap()
        {
            HasKey(t => t.PessoaJuridicaMovimentoID);

            Property(t => t.Nome).IsOptional().HasMaxLength(200);
            Property(t => t.Email).IsOptional().HasMaxLength(200);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.OrigemValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.RazaoSocial).IsOptional().HasMaxLength(200);
            Property(t => t.InscricaoEstadual).IsOptional().HasMaxLength(20);
            Property(t => t.InscricaoMunicipal).IsOptional().HasMaxLength(20);
            Property(t => t.UnidadeFederativaCartorioJuntaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("PessoaJuridicaMovimento", "dbo");

            HasRequired(x => x.PessoaJuridica).WithMany(x => x.Movimentos).HasForeignKey(x => x.PessoaJuridicaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.NaturezaJuridica).WithMany().HasForeignKey(x => x.NaturezaJuridicaID);
        }
    }
}