namespace Mapping.Logic.Modules.Financeiro
{
    using Domain.Logic.Entities.Financeiro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class TituloMap : EntityTypeConfiguration<Titulo>
    {
        public TituloMap()
        {
            //// Primary Key
            HasKey(t => t.TituloID);

            Property(t => t.TipoTituloValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoCriterioCobrancaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.MensagemBoleto).IsOptional().HasMaxLength(200);

            ToTable("Titulo", "dbo");

            HasRequired(x => x.Pessoa).WithMany(x => x.TitulosFinanceiro).HasForeignKey(x => x.PessoaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasRequired(x => x.TipoCriterioCobranca).WithMany().HasForeignKey(x => x.TipoCriterioCobrancaID);
            HasOptional(x => x.NaturezaFinanceira).WithMany().HasForeignKey(x => x.NaturezaFinanceiraID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.DebitoPlanoContasContabil).WithMany().HasForeignKey(x => x.DebitoPlanoContasContabilID);
            HasOptional(x => x.CreditoPlanoContasContabil).WithMany().HasForeignKey(x => x.CreditoPlanoContasContabilID);
            HasOptional(x => x.Restricao).WithMany().HasForeignKey(x => x.RestricaoID);
            HasOptional(t => t.Servico).WithMany(t => t.TitulosFinanceiro).HasForeignKey(t => t.ServicoID);
            HasMany(t => t.TitulosOrigem).WithMany(t => t.TitulosDestino).Map(m =>
            {
                m.ToTable("TituloRenegociacao");
                m.MapLeftKey("TituloDestinoID");
                m.MapRightKey("TituloOrigemID");
            });
        }
    }
}