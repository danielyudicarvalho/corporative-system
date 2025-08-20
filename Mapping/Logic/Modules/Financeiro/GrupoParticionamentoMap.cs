namespace Mapping.Logic.Modules.Financeiro
{
    using Domain.Logic.Entities.Financeiro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class GrupoParticionamentoMap : EntityTypeConfiguration<GrupoParticionamento>
    {
        public GrupoParticionamentoMap()
        {            
            // Primary Key
            HasKey(t => t.GrupoParticionamentoID);

            Property(t => t.Nome).IsRequired();

            Property(t => t.SituacaoValorID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();
            Property(t => t.UsuarioCadastroID).IsRequired();

            // Table & Column Mappings
            ToTable("GrupoParticionamento");
            Property(t => t.GrupoParticionamentoID).HasColumnName("GrupoParticionamentoID");
            Property(t => t.Nome).HasColumnName("Nome");            
            

            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");

            // Relationships                        
        }
    }
}