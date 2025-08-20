namespace Mapping.Logic.Modules.Administracao
{
    using Domain.Logic.Entities.Administracao;
    using System.Data.Entity.ModelConfiguration;
    using System.ComponentModel.DataAnnotations.Schema;

    public class ExpedienteMap : EntityTypeConfiguration<Expediente>
    {
        public ExpedienteMap()
        {
            HasKey(t=>t.ExpedienteID);

            ToTable("Expediente", "dbo");

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
           
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(d => d.UsuarioAtualizacaoID);

            HasOptional(t => t.Perfil).WithMany().HasForeignKey(d => d.PerfilID);
        }
    }
}
