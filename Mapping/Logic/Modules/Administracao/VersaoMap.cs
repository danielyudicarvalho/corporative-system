using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Administracao;

namespace Mapping.Logic.Modules.Administracao
{
    public class VersaoMap : EntityTypeConfiguration<Versao>
    {
        public VersaoMap()
        {
            // Primary Key
            HasKey(t => t.VersaoID);
            Property(t => t.NomeVersao).HasColumnName("Versao");
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoVersaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            // Table & Column Mappings
            ToTable("Versao");


            HasRequired(x => x.UsuarioCadastro)
                .WithMany()
                .HasForeignKey(x => x.UsuarioCadastroID);

            HasOptional(x => x.UsuarioAtualizacao)
                .WithMany()
                .HasForeignKey(x => x.UsuarioAtualizacaoID);

            HasOptional(x => x.SumarioAnexo)
                .WithMany()
                .HasForeignKey(x => x.SumarioAnexoID);

            Ignore(x => x.Anexo);

        }
    }
}
