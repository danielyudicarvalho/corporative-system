namespace Mapping.Logic.Modules.Cadastro.RenovacaoTerco
{
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class CalendarioRenovacaoTercoMap : EntityTypeConfiguration<CalendarioRenovacaoTerco>
    {
        public CalendarioRenovacaoTercoMap()
        {
            HasKey(p => p.CalendarioRenovacaoTercoID);

            Property(t => t.TipoOpcaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("CalendarioRenovacaoTerco", "dbo");

            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}