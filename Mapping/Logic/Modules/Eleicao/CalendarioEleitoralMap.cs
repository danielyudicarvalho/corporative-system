namespace Mapping.Logic.Modules.Eleicao
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Eleicao;
    public class CalendarioEleitoralMap : EntityTypeConfiguration<CalendarioEleitoral>
    {
        public CalendarioEleitoralMap()
        {
            HasKey(x => x.CalendarioEleitoralID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.TipoCalendarioEleitoralValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("CalendarioEleitoral", "dbo");

            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

        }
    }
}
