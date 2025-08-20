namespace Mapping.Logic.Modules.Receituario.Credenciamento
{
    using Domain.Logic.Entities.Receituario.Credenciamento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ReceitaAgroCredenciamentoMap : EntityTypeConfiguration<ReceitaAgroCredenciamento>
    {
        public ReceitaAgroCredenciamentoMap()
        {
            HasKey(t => t.ReceitaAgroCredenciamentoID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ReceitaAgroCredenciamento");

            HasRequired(t => t.UsuarioWbs).WithMany(t => t.Credenciados).HasForeignKey(t => t.UsuarioWbsID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}