namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria.AlcadaAprovacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaAlcadaAprovacaoMap : EntityTypeConfiguration<DiariaAlcadaAprovacao>
    {
        public DiariaAlcadaAprovacaoMap()
        {
            HasKey(t => t.DiariaAlcadaAprovacaoID);

            Property(t => t.TipoParticipacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaAlcadaAprovacao", "dbo");

            HasRequired(t => t.Area).WithMany(t => t.AlcadasAprovacoes).HasForeignKey(t => t.AreaID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}