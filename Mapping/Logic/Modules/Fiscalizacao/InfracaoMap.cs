using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Fiscalizacao;

namespace Mapping.Logic.Modules.Fiscalizacao
{
    public class InfracaoMap : EntityTypeConfiguration<Infracao>
    {
        public InfracaoMap()
        {
            HasKey(t => t.InfracaoID);
            Property(t => t.Nome).HasMaxLength(200).IsRequired();
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None).IsRequired();
            Property(t => t.UsuarioCadastroID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();
            Property(t => t.UsuarioAtualizacaoID).IsOptional();
            Property(t => t.DataAtualizacao).IsOptional();

            ToTable("Infracao", "dbo");
            
            Property(t => t.Nome).HasColumnName("Nome");
            Property(t => t.InfracaoID).HasColumnName("InfracaoID");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");

        }
    }
}
