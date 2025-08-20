using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Cadastro.Noticia
{
 using Domain.Logic.Entities.Cadastro.Noticia;
    public class NoticiaMap : EntityTypeConfiguration<Noticia>
    {
        public NoticiaMap()
        {
            // Primary Key
            HasKey(t => t.NoticiaID);

            // Table & Column Mappings
            ToTable("Noticia");

            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.Titulo).HasColumnName("Titulo");
            Property(t => t.Descricao).HasColumnName("Descricao");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.UsuarioAtivacaoID).HasColumnName("UsuarioAtivacaoID");
            Property(t => t.DataAtivacao).HasColumnName("DataAtivacao");

            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtivacao).WithMany().HasForeignKey(x => x.UsuarioAtivacaoID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

            Ignore(x => x.Anexo);

            HasMany(t => t.Perfis)
                    .WithMany()
                    .Map(m =>
                    {
                        m.ToTable("NoticiaPerfil");
                        m.MapLeftKey("NoticiaID");
                        m.MapRightKey("PerfilID");
                    });
        }
    }
}
