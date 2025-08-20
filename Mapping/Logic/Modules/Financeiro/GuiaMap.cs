namespace Mapping.Logic.Modules.Financeiro
{
    using Domain.Logic.Entities.Financeiro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    public class GuiaMap : EntityTypeConfiguration<Guia>
    {
        public GuiaMap()
        {
            HasKey(t => t.GuiaID);

            Property(t => t.FormaPagamentoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.Descricao).IsOptional().HasMaxLength(200);

            ToTable("Guia", "dbo");

            HasRequired(x => x.CriterioCobranca).WithMany(t => t.Guias).HasForeignKey(x => x.CriterioCobrancaID);
            HasRequired(x => x.Titulo).WithMany(x => x.Guias).HasForeignKey(x => x.TituloID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasRequired(x => x.NaturezaFinanceira).WithMany().HasForeignKey(x => x.NaturezaFinanceiraID);
            HasRequired(x => x.DebitoPlanoContasContabil).WithMany().HasForeignKey(x => x.DebitoPlanoContasContabilID);
            HasRequired(x => x.CreditoPlanoContasContabil).WithMany().HasForeignKey(x => x.CreditoPlanoContasContabilID);
            HasOptional(x => x.Boleto).WithMany(x => x.Guias).HasForeignKey(x => x.BoletoID);
            HasOptional(x => x.BoletoSubstituto).WithMany().HasForeignKey(x => x.BoletoSubstitutoID);
            HasOptional(x => x.GuiaSubstituida).WithMany(x=> x.GuiasSubstitutas).HasForeignKey(x => x.GuiaSubstituidaID);
            HasOptional(x => x.AcrescimoDecrescimo).WithMany().HasForeignKey(x => x.AcrescimoDecrescimoID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}