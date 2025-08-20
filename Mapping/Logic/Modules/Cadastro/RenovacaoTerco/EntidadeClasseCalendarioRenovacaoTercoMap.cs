namespace Mapping.Logic.Modules.Cadastro.RenovacaoTerco
{
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class EntidadeClasseCalendarioRenovacaoTercoMap : EntityTypeConfiguration<EntidadeClasseCalendarioRenovacaoTerco>
    {
        public EntidadeClasseCalendarioRenovacaoTercoMap()
        {
            HasKey(x => x.EntidadeClasseCalendarioRenovacaoTercoID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("EntidadeClasseCalendarioRenovacaoTerco");

            // Relationships            
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasRequired(x => x.EntidadeClasse).WithMany().HasForeignKey(x => x.EntidadeClassePessoaID);
            HasRequired(x => x.Calendario).WithMany(t => t.EntidadesDeClasse).HasForeignKey(x => x.CalendarioRenovacaoTercoID);
        }
    }
}