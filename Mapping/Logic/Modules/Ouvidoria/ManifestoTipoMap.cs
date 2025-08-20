using Domain.Logic.Entities.Ouvidoria;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Ouvidoria
{
    public class ManifestoTipoMap : EntityTypeConfiguration<ManifestoTipo>
    {
        public ManifestoTipoMap()
        {
            // Primary Key
            HasKey(t => t.ManifestoTipoID);
            Property(t => t.ServicoIDAssunto).IsRequired();
            Property(t => t.Descricao).IsRequired();
            Property(t => t.SituacaoValorID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();
            Property(t => t.UsuarioCadastroID).IsRequired();

            // Table & Column Mappings
            ToTable("ManifestoTipo");

            Property(t => t.ManifestoTipoID).HasColumnName("ManifestoTipoID");
            Property(t => t.ServicoIDAssunto).HasColumnName("ServicoIDAssunto").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.Descricao).HasColumnName("Descricao");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            
            HasRequired(x => x.ServicoAssunto).WithMany(x => x.ManifestoTipos).HasForeignKey(x => x.ServicoIDAssunto);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);

            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}