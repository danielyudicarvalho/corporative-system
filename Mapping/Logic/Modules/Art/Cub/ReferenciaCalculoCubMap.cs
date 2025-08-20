using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Art.Cub;

namespace Mapping.Logic.Modules.Art.Cub
{
    public class ReferenciaCalculoCubMap : EntityTypeConfiguration<ReferenciaCalculoCub>
    {
        public ReferenciaCalculoCubMap()
        {
            HasKey(x => x.ReferenciaCalculoCubID);

            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ReferenciaCalculoCub", "dbo");

            HasRequired(a => a.UsuarioCadastro).WithMany().HasForeignKey(a => a.UsuarioCadastroID);
            HasOptional(a => a.UsuarioAtualizacao).WithMany().HasForeignKey(a => a.UsuarioAtualizacaoID);
        }
    }
}
