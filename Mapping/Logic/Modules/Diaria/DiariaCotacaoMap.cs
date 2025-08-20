namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria.Cotacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaCotacaoMap : EntityTypeConfiguration<DiariaCotacao>
    {
        public DiariaCotacaoMap()
        {
            HasKey(x => x.DiariaCotacaoID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaCotacao", "dbo");

            HasRequired(x => x.Solicitacao).WithMany(t => t.Cotacoes).HasForeignKey(x => x.DiariaSolicitacaoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.Motivo).WithMany().HasForeignKey(x => x.DiariaMotivoID);
            HasOptional(x => x.CotacaoAnterior).WithMany().HasForeignKey(x => x.DiariaCotacaoAnteriorID);
            HasMany(t => t.Anexos).WithMany().Map(m =>
            {
                m.ToTable("DiariaCotacaoAnexo");
                m.MapLeftKey("DiariaCotacaoID");
                m.MapRightKey("SumarioAnexoID");
            });
        }
    }
}