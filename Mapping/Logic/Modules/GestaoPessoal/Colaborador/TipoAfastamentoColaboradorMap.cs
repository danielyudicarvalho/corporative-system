namespace Mapping.Logic.Modules.GestaoPessoal.Colaborador
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Afastamento;
    using System.Data.Entity.ModelConfiguration;
    public class TipoAfastamentoColaboradorMap : EntityTypeConfiguration<TipoAfastamentoColaborador>
    {
        public TipoAfastamentoColaboradorMap()
        {
            ToTable("TipoAfastamentoColaborador", "dbo");

            HasKey(x => x.TipoAfastamentoColaboradorID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);            
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}
