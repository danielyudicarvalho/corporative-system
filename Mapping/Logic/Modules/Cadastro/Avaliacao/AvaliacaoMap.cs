using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Cadastro.Avaliacao
{
    using Domain.Logic.Entities.Cadastro.Avaliacao;

    public class AvaliacaoMap : EntityTypeConfiguration<Avaliacao>
    {
        public AvaliacaoMap()
        {
            // Primary Key
            HasKey(t => t.AvaliacaoID);

            // Properties
            Property(t => t.Descricao).IsRequired().HasMaxLength(150);
            Property(t => t.DataInicial).IsRequired();
            Property(t => t.DataFinal).IsRequired();
            Property(t => t.TipoAvaliacaoID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UsuarioCadastroID).IsRequired();
            Property(t => t.UsuarioAtualizacaoID).IsOptional();
            Property(t => t.DataCadastro).IsRequired();
            Property(t => t.DataAtualizacao).IsOptional();

            // Table & Column Mappings
            ToTable("Avaliacao", "dbo");

            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

           

        }
    }
}
