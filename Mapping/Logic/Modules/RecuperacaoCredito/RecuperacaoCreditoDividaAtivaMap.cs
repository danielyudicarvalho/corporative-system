namespace Mapping.Logic.Modules.RecuperacaoCredito
{
    using Domain.Logic.Entities.RecuperacaoCredito;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class RecuperacaoCreditoDividaAtivaMap : EntityTypeConfiguration<RecuperacaoCreditoDividaAtiva>
    {
        public RecuperacaoCreditoDividaAtivaMap()
        {
            HasKey(x => x.RecuperacaoCreditoDividaAtivaID);

            Property(x => x.NumeroProcesso).IsRequired().HasMaxLength(20);
            Property(x => x.NumeroCDA).IsOptional().HasMaxLength(20);
            Property(x => x.NumeroAcaoExecucaoFiscal).IsOptional().HasMaxLength(20);
            Property(x => x.Observacao).IsOptional();
            Property(x => x.FaseValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.TipoCobrancaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.TipoProcessoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("RecuperacaoCreditoDividaAtiva", "dbo");

            HasRequired(x => x.RecuperacaoCredito).WithMany(x => x.DividasAtivas).HasForeignKey(x => x.RecuperacaoCreditoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);

            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}