namespace Mapping.Logic.Modules.DividaAtiva.Executiva.Acompanhamento
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.DividaAtiva.Executiva.Acompanhamento;
    public class ExecucaoFiscalAcompanhamentoTipoMap : EntityTypeConfiguration<ExecucaoFiscalAcompanhamentoTipo>
    {
        public ExecucaoFiscalAcompanhamentoTipoMap()
        {
            HasKey(x => x.ExecucaoFiscalAcompanhamentoTipoID);

            Property(t => t.TipoMetadadoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoAcompanhamentoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ExecucaoFiscalAcompanhamentoTipo", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}
