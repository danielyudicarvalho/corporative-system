namespace Mapping.Logic.Modules.DividaAtiva
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.DividaAtiva;
    public class DividaAtivaNotificacaoInscricaoMap : EntityTypeConfiguration<DividaAtivaNotificacaoInscricao>
    {
        public DividaAtivaNotificacaoInscricaoMap()
        {
            HasKey(x => x.DividaAtivaNotificacaoInscricaoID);


            ToTable("DividaAtivaNotificacaoInscricao", "dbo");

            HasOptional(t => t.ProcessoAdmDocumento).WithMany().HasForeignKey(t => t.ProcessoAdmDocumentoID);
            HasOptional(t => t.ProcessoAdmPostagem).WithMany(t => t.NotificacoesInscricaoDividaAtiva).HasForeignKey(t => t.ProcessoAdmPostagemID);
            HasRequired(t => t.EnderecoCorrespondencia).WithMany().HasForeignKey(t => t.EnderecoCorrespondenciaID);
            HasRequired(t => t.Protocolo).WithMany().HasForeignKey(t => t.ProtocoloID);
            HasRequired(x => x.Cobranca).WithOptional(x => x.NotificacaoInscricao);
        }
    }
}
