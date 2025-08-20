namespace Mapping.Logic.Modules.GestaoPessoal.Colaborador
{
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Afastamento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ColaboradorAfastamentoMap : EntityTypeConfiguration<ColaboradorAfastamento>
    {
        public ColaboradorAfastamentoMap()
        {
            ToTable("ColaboradorAfastamento", "dbo");


            HasKey(x => x.ColaboradorAfastamentoID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(t => t.Colaborador).WithMany(t=>t.Afastamentos).HasForeignKey(t => t.ColaboradorID);

            HasRequired(t => t.TipoAfastamento).WithMany().HasForeignKey(t => t.TipoAfastamentoColaboradorID);

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}
