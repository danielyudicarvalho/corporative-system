namespace Mapping.Logic.Modules.DividaAtiva
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.DividaAtiva;
    public class DividaAtivaTermoInscricaoMap : EntityTypeConfiguration<DividaAtivaTermoInscricao>
    {
        public DividaAtivaTermoInscricaoMap()
        {
            HasKey(x => x.DividaAtivaTermoInscricaoID);


            ToTable("DividaAtivaTermoInscricao", "dbo");

            HasRequired(t => t.ProcessoAdmDocumento).WithMany().HasForeignKey(t => t.ProcessoAdmDocumentoID);
            HasRequired(t => t.Livro).WithMany(t => t.Termos).HasForeignKey(t => t.DividaAtivaLivroID);
            HasRequired(t => t.UsuarioAssinador).WithMany().HasForeignKey(t => t.UsuarioAssinadorID);
            HasRequired(t => t.EnderecoCorrespondencia).WithMany().HasForeignKey(t => t.EnderecoCorrespondenciaID);
            HasRequired(t => t.Protocolo).WithMany().HasForeignKey(t => t.ProtocoloID);
            HasRequired(x => x.Cobranca).WithOptional(x => x.TermoInscricao);
        }
    }
}
