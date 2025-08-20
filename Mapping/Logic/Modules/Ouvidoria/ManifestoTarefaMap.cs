using Domain.Logic.Entities.Ouvidoria;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Ouvidoria
{
    public class ManifestoTarefaMap : EntityTypeConfiguration<ManifestoTarefa>
    {
        public ManifestoTarefaMap()
        {
            // Primary Key
            HasKey(t => t.ManifestoTarefaID);
            Property(t => t.ManifestoID).IsRequired();
            Property(t => t.TarefaID).IsRequired();
            Property(t => t.SituacaoValorID).IsRequired();
            Property(t => t.UsuarioCadastroID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();

            // Table & Column Mappings
            ToTable("ManifestoTarefa");

            Property(t => t.ManifestoTarefaID).HasColumnName("ManifestoTarefaID");
            Property(t => t.ManifestoID).HasColumnName("ManifestoID");
            Property(t => t.TarefaID).HasColumnName("TarefaID");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");

            
            HasRequired(x => x.Manifesto).WithMany(x => x.ManifestoTarefas).HasForeignKey(x => x.ManifestoID);
            HasRequired(x => x.Tarefa).WithMany().HasForeignKey(x => x.TarefaID);
            
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}