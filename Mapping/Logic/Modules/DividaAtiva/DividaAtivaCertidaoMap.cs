namespace Mapping.Logic.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    public class DividaAtivaCertidaoMap : EntityTypeConfiguration<DividaAtivaCertidao>
    {
        public DividaAtivaCertidaoMap()
        {
            HasKey(t => t.DividaAtivaCertidaoID);

            Property(t => t.Numero).IsRequired().HasMaxLength(DividaAtivaCertidao.QtdMaximaCaracteresNumero);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DividaAtivaCertidao", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.Cartorio).WithMany().HasForeignKey(x => x.CartorioID);
            HasOptional(t => t.CertidaoDividaAtivaAnterior).WithMany().HasForeignKey(t => t.DividaAtivaCertidaoAnteriorID);
            HasOptional(t => t.DividaAtivaCobrancaExecucaoFiscal).WithMany(t => t.CertidoesDividaAtiva).HasForeignKey(t => t.DividaAtivaCobrancaExecucaoFiscalID);
            HasOptional(t => t.UsuarioAssinatura).WithMany().HasForeignKey(t => t.UsuarioAssinaturaID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasOptional(t => t.ProcessoAdmDocumento).WithMany().HasForeignKey(t => t.ProcessoAdmDocumentoID);
            HasOptional(t => t.Protocolo).WithMany().HasForeignKey(t => t.ProtocoloID);
            HasOptional(t => t.TermoInscricao).WithMany(x => x.CDAs).HasForeignKey(x => x.DividaAtivaTermoInscricaoID);
        }
    }
}