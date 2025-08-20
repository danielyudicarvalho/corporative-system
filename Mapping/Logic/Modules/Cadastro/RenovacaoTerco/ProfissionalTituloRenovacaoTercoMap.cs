namespace Mapping.Logic.Modules.Cadastro.RenovacaoTerco
{
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using System.Data.Entity.ModelConfiguration;

    public class ProfissionalTituloRenovacaoTercoMap : EntityTypeConfiguration<ProfissionalTituloRenovacaoTerco>
    {
        public ProfissionalTituloRenovacaoTercoMap()
        {
            HasKey(t => t.ProfissionalTituloRenovacaoTercoID);

            ToTable("ProfissionalTituloRenovacaoTerco", "dbo");

            HasRequired(t => t.ProfissionalSistema).WithMany(t => t.Renovacoes).HasForeignKey(t => t.ProfissionalSistemaID);
            HasRequired(t => t.TituloProfissional).WithMany(t => t.Renovacoes).HasForeignKey(t => t.TituloProfissionalID);
            HasMany(t => t.Calendarios).WithMany(t => t.Titulos).Map(t =>
             {
                 t.ToTable("ProfissionalCalendarioRenovacaoTerco", "dbo");
                 t.MapLeftKey("ProfissionalTituloRenovacaoTercoID");
                 t.MapRightKey("CalendarioRenovacaoTercoID");
             });
        }
    }
}