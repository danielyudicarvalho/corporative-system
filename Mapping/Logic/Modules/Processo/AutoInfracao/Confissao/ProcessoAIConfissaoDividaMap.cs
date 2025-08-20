namespace Mapping.Logic.Modules.Processo.AutoInfracao.Confissao
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Processo.AutoInfracao.Confissao;

    public class ProcessoAIConfissaoDividaMap : EntityTypeConfiguration<ProcessoAIConfissaoDivida>
    {
        public ProcessoAIConfissaoDividaMap()
        {
            HasKey(x => x.ProcessoAIConfissaoDividaID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ProcessoAIConfissaoDivida", "dbo");

            HasRequired(x => x.ProcessoAdmDocumento).WithMany().HasForeignKey(x => x.ProcessoAdmDocumentoID);
            HasRequired(x => x.ProcessoAIJulgamento).WithMany().HasForeignKey(x => x.ProcessoAIJulgamentoID);
            HasRequired(x => x.ProcessoAutoInfracao).WithMany(x => x.ConfissoesDeDivida).HasForeignKey(x => x.ProcessoAutoInfracaoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

            Ignore(t => t.Anexo);
        }
    }
}