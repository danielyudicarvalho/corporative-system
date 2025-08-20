namespace Mapping.Logic.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaTermoConfissaoHistoricoMap : EntityTypeConfiguration<DividaAtivaTermoConfissaoHistorico>
    {
        public DividaAtivaTermoConfissaoHistoricoMap()
        {
            HasKey(t => t.DividaAtivaTermoConfissaoHistoricoID);

            Property(t => t.AcaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DividaAtivaTermoConfissaoHistorico", "dbo");

            HasRequired(t => t.DividaAtivaTermoConfissao).WithMany(t => t.Historicos).HasForeignKey(t => t.DividaAtivaTermoConfissaoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.Colaborador).WithMany().HasForeignKey(t => t.ColaboradorID);
            HasOptional(t => t.PrimeiraTestemunha).WithMany().HasForeignKey(t => t.UsuarioPrimeiraTestemunhaID);
            HasOptional(t => t.SegundaTestemunha).WithMany().HasForeignKey(t => t.UsuarioSegundaTestemunhaID);
            HasOptional(t => t.RepresentanteLegal).WithMany().HasForeignKey(t => t.UsuarioRepresentanteLegalID);
            HasOptional(t => t.UsuarioDevedor).WithMany().HasForeignKey(t => t.UsuarioDevedorID);
        }
    }
}