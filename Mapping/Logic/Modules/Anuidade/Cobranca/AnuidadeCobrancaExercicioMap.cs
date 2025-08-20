namespace Mapping.Logic.Modules.Anuidade.Cobranca
{
    using Domain.Logic.Entities.Anuidade.Cobranca;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class AnuidadeCobrancaExercicioMap : EntityTypeConfiguration<AnuidadeCobrancaExercicio>
    {
        public AnuidadeCobrancaExercicioMap()
        {
            HasKey(t => t.AnuidadeCobrancaExercicioID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("AnuidadeCobrancaExercicio", "dbo");

            HasRequired(t => t.AnuidadeCobranca).WithMany(t => t.Exercicios).HasForeignKey(t => t.AnuidadeCobrancaID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}