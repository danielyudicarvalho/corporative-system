namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria.AlcadaAprovacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaAlcadaAprovacaoAprovadorMap : EntityTypeConfiguration<DiariaAlcadaAprovacaoAprovador>
    {
        public DiariaAlcadaAprovacaoAprovadorMap()
        {
            HasKey(t => t.DiariaAlcadaAprovacaoAprovadorID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaAlcadaAprovacaoAprovador", "dbo");

            HasRequired(t => t.AlcadaAprovacao).WithMany(t => t.Aprovadores).HasForeignKey(t => t.DiariaAlcadaAprovacaoID);
            HasRequired(t => t.Area).WithMany().HasForeignKey(t => t.AreaID);
            HasRequired(t => t.Cargo).WithMany(t => t.AprovadoresDiarias).HasForeignKey(t => t.CargoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}