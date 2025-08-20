namespace Mapping.Logic.Modules.Reuniao.Pauta
{
    using Domain.Logic.Entities.Reuniao.Pauta;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ReuniaoPautaItemMap : EntityTypeConfiguration<ReuniaoPautaItem>
    {
        public ReuniaoPautaItemMap()
        {
            HasKey(x => x.ReuniaoPautaItemID);

            Property(t => t.OrdemCompleta).IsRequired().HasMaxLength(60);
            Property(x => x.AcaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ReuniaoPautaItem", "dbo");

            HasRequired(x => x.Pauta).WithMany(x => x.Itens).HasForeignKey(x => x.ReuniaoPautaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);

            HasOptional(x => x.ItemPai).WithMany(x => x.ItensFilhos).HasForeignKey(x => x.ReuniaoPautaItemPaiID);
            HasOptional(x => x.Configurador).WithMany(t => t.ItensDePauta).HasForeignKey(x => x.ReuniaoConfiguradorPautaID);
            HasOptional(x => x.JulgamentoProcessoAutoInfracao).WithMany(x=>x.ItensDePauta).HasForeignKey(x => x.ProcessoAIJulgamentoID);
            HasOptional(x => x.ProcessoAtendimento).WithMany().HasForeignKey(x => x.ProcessoAtendimentoID);
            HasOptional(x => x.ProcessoAdministrativo).WithMany().HasForeignKey(x => x.ProcessoAdministrativoID);
            HasOptional(x => x.ProcessoAdmDocumento).WithMany().HasForeignKey(x => x.ProcessoAdmDocumentoID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}