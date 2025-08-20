namespace Mapping.Logic.Modules.Processo.AutoInfracao.Confissao
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Processo.AutoInfracao.Confissao;

    public class ProcessoAIConfissaoDividaParcelaMap : EntityTypeConfiguration<ProcessoAIConfissaoDividaParcela>
    {
        public ProcessoAIConfissaoDividaParcelaMap()
        {
            HasKey(x => x.ProcessoAIConfissaoDividaParcelaID);

            Property(t => t.NossoNumero).IsOptional().HasMaxLength(18);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ProcessoAIConfissaoDividaParcela", "dbo");

            HasRequired(x => x.ConfissaoDivida).WithMany(x => x.Parcelas).HasForeignKey(x => x.ProcessoAIConfissaoDividaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.Boleto).WithMany(g => g.ParcelasProcessoAiConfissao).HasForeignKey(x => x.BoletoID);
            HasOptional(x => x.ParcelaSubstituta).WithMany(x => x.ParcelasSubstituidas).HasForeignKey(x => x.ParcelaSubstitutaID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

            HasMany(t => t.Guias).WithMany().Map(m =>
            {
                m.ToTable("ProcessoAIConfissaoDividaParcelaGuia");
                m.MapLeftKey("ProcessoAIConfissaoDividaParcelaID");
                m.MapRightKey("GuiaID");
            });

        }
    }
}
