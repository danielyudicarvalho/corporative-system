namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class FeriadoAnoMap : EntityTypeConfiguration<FeriadoAno>
    {
        public FeriadoAnoMap()
        {
            HasKey(t => t.FeriadoAnoID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.Justificativa).IsOptional().HasMaxLength(500);

            ToTable("FeriadoAno", "dbo");

            HasRequired(t => t.Feriado).WithMany(t => t.FeriadosAno).HasForeignKey(d => d.FeriadoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(d => d.UsuarioCadastroID);
            HasRequired(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(d => d.UsuarioAtualizacaoID);
        }
    }
}