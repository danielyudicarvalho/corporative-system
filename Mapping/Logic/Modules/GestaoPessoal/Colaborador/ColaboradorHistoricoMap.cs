namespace Mapping.Logic.Modules.GestaoPessoal.Colaborador
{
    using Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ColaboradorHistoricoMap : EntityTypeConfiguration<ColaboradorHistorico>
    {
        public ColaboradorHistoricoMap()
        {
            HasKey(t => t.ColaboradorHistoricoID);

            Property(t => t.NumeroConselho).IsOptional().HasMaxLength(20);
            Property(t => t.AcaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ColaboradorHistorico", "dbo");

            HasRequired(t => t.Colaborador).WithMany(t => t.Historicos).HasForeignKey(t => t.ColaboradorID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.PessoaFisica).WithMany().HasForeignKey(t => t.PessoaFisicaID);
        }
    }
}