namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaMotivoMap : EntityTypeConfiguration<DiariaMotivo>
    {
        public DiariaMotivoMap()
        {
            HasKey(x => x.DiariaMotivoID);

            Property(t => t.Descricao).IsRequired().HasMaxLength(200);
            Property(x => x.TipoMotivoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaMotivo", "dbo");

            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.Valor).WithMany().HasForeignKey(x => x.ValorID);
        }
    }
}