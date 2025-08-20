namespace Mapping.Logic.Modules.GestaoPessoal.Colaborador
{
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Acesso;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    public class ColaboradorAcessoForaExpedienteMap : EntityTypeConfiguration<ColaboradorAcessoForaExpediente>
    {
        public ColaboradorAcessoForaExpedienteMap()
        {
            ToTable("ColaboradorAcessoForaExpediente", "dbo");

            HasKey(x => x.ColaboradorAcessoForaExpedienteID);


            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(t => t.Colaborador).WithMany(t => t.AcessosForaExpediente).HasForeignKey(t => t.ColaboradorID);           

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);

        }
    }
}
