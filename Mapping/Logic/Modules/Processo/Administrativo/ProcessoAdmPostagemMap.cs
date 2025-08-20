namespace Mapping.Logic.Modules.Processo.Administrativo
{
    using Domain.Logic.Entities.Processo.Administrativo.Postagem;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProcessoAdmPostagemMap : EntityTypeConfiguration<ProcessoAdmPostagem>
    {
        public ProcessoAdmPostagemMap()
        {
            HasKey(t => t.ProcessoAdmPostagemID);

            Property(t => t.Link).IsOptional().HasMaxLength(156);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoPostagemValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoPublicacaoDiarioOficialValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ProcessoAdmPostagem", "dbo");

            HasRequired(t => t.ProcessoAdministrativo).WithMany(t => t.ControleDePostagens).HasForeignKey(t => t.ProcessoAdministrativoID);
            HasRequired(t => t.UltimoControlePostagem).WithMany().HasForeignKey(t => t.UltimoControlePostagemID);
            HasRequired(t => t.AreaCadastro).WithMany(t=>t.ProcessoAdmPostagens).HasForeignKey(t => t.AreaCadastroID);
            HasRequired(t => t.Pessoa).WithMany().HasForeignKey(t => t.PessoaID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.ProcessoAdmDocumento).WithMany(x=>x.PostagensProcessoAdm).HasForeignKey(t => t.ProcessoAdmDocumentoID);
            HasOptional(t => t.ProcessoAdmDocumentoDiarioOficial).WithMany().HasForeignKey(t => t.ProcessoAdmDocumentoDiarioOficialID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}