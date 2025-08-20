namespace Mapping.Logic.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaTermoConfissaoMap : EntityTypeConfiguration<DividaAtivaTermoConfissao>
    {
        public DividaAtivaTermoConfissaoMap()
        {
            HasKey(t => t.DividaAtivaTermoConfissaoID);

            Property(x => x.NomeInteressado).IsRequired().HasMaxLength(200);
            Property(x => x.CpfCnpjInteressado).IsRequired().HasMaxLength(14);
            Property(t => t.Numero).IsRequired().HasMaxLength(17);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DividaAtivaTermoConfissao", "dbo");

            HasRequired(t => t.ProcessoAdministrativo).WithMany().HasForeignKey(t => t.ProcessoAdministrativoID);
            HasRequired(t => t.PessoaInteressado).WithMany(x => x.TermosConfissaoDividaAtiva).HasForeignKey(t => t.PessoaInteressadoID);
            HasRequired(t => t.MemoriaCalculo).WithMany(t => t.TermosConfissao).HasForeignKey(t => t.DividaAtivaMemoriaCalculoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasRequired(t => t.UsuarioDevedor).WithMany().HasForeignKey(t => t.UsuarioDevedorID);
            HasOptional(t => t.Colaborador).WithMany().HasForeignKey(t => t.ColaboradorID);
            HasOptional(t => t.PrimeiraTestemunha).WithMany().HasForeignKey(t => t.UsuarioPrimeiraTestemunhaID);
            HasOptional(t => t.SegundaTestemunha).WithMany().HasForeignKey(t => t.UsuarioSegundaTestemunhaID);
            HasOptional(t => t.RepresentanteLegal).WithMany().HasForeignKey(t => t.UsuarioRepresentanteLegalID);
            HasOptional(t => t.DocumentoTermoConfissao).WithMany().HasForeignKey(t => t.ProcessoAdmDocumentoID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasOptional(x => x.CalendarioRecuperacaoCredito).WithMany().HasForeignKey(x => x.CalendarioID);
        }
    }
}