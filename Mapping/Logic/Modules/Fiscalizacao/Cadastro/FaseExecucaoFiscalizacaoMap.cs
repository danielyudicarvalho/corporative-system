using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Fiscalizacao.Cadastro;

namespace Mapping.Logic.Modules.Fiscalizacao.Cadastro
{
    public class FaseExecucaoFiscalizacaoMap : EntityTypeConfiguration<FaseExecucaoFiscalizacao>
    {
        public FaseExecucaoFiscalizacaoMap()
        {
            // Primary Key
            HasKey(t => t.FaseExecucaoFiscalizacaoID);
            Property(t => t.Descricao).IsRequired().HasMaxLength(200);
            Property(t => t.SituacaoValorID).IsRequired();
            Property(t => t.UsuarioCadastroID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();

            // Table & Column Mappings
            ToTable("FaseExecucaoFiscalizacao");

            Property(t => t.FaseExecucaoFiscalizacaoID).HasColumnName("FaseExecucaoFiscalizacaoID");
            Property(t => t.Descricao).HasColumnName("Descricao");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");

            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}
