namespace Mapping.Logic.Modules.GestaoDocumento
{
    using Domain.Logic.Entities.GestaoDocumento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class GeDocAcessoRapidoMap : EntityTypeConfiguration<GeDocAcessoRapido>
    {
        public GeDocAcessoRapidoMap()
        {
            HasKey(x => x.GeDocAcessoRapidoID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("GeDocAcessoRapido", "dbo");

            HasRequired(x => x.Documento).WithMany(t => t.AcessosRapidos).HasForeignKey(x => x.GeDocID);
            HasRequired(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}