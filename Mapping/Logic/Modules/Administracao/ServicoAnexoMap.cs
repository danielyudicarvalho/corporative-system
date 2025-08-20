namespace Mapping.Logic.Modules.Administracao
{
    using Domain.Logic.Entities.Administracao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ServicoAnexoMap : EntityTypeConfiguration<ServicoAnexo>
    {
        public ServicoAnexoMap()
        {
            HasKey(t => new { t.ServicoID, t.TipoAnexoValorID, t.AnexoItem });

            Property(t => t.TipoAnexoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoSexoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ServicoAnexo");

            HasRequired(t => t.Servico).WithMany(t => t.ServicoAnexos).HasForeignKey(d => d.ServicoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(d => d.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(d => d.UsuarioAtualizacaoID);
        }
    }
}