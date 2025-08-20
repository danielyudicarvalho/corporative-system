using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Cadastro.RenovacaoTerco;

namespace Mapping.Logic.Modules.Cadastro
{
    public class EntidadeClasseModalidadeMap : EntityTypeConfiguration<EntidadeClasseModalidade>
    {
        public EntidadeClasseModalidadeMap()
        {
            HasKey(x => x.EntidadeClasseModalidadeID);

            ToTable("EntidadeClasseModalidade");
            Property(t => t.EntidadeClasseModalidadeID).HasColumnName("EntidadeClasseModalidadeID");
            Property(t => t.PessoaJuridicaID).HasColumnName("PessoaJuridicaID");
            Property(t => t.ModalidadeCursoValorID).HasColumnName("ModalidadeCursoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            // Relationships
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasRequired(x => x.EntidadeClasse).WithMany(x=>x.Modalidades).HasForeignKey(x => x.PessoaJuridicaID);

            Ignore(x => x.Selecionado);
        }
    }
}
