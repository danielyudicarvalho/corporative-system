namespace Mapping.Logic.Modules.Fiscalizacao.FichaVisita
{
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class FichaVisitaSituacaoMap : EntityTypeConfiguration<FichaVisitaSituacao>
    {
        public FichaVisitaSituacaoMap()
        {
            HasKey(t => t.FichaVisitaSituacaoID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("FichaVisitaSituacao", "dbo");

            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasRequired(x => x.FichaVisita).WithMany(x => x.Situacoes).HasForeignKey(x => x.FichaVisitaID);
            HasOptional(x => x.Motivo).WithMany().HasForeignKey(x => x.MotivoFiscalizacaoID);

            HasMany(t => t.Motivos).WithMany().Map(m =>
            {
                m.ToTable("FichaVisitaSituacaoMotivo");
                m.MapLeftKey("FichaVisitaSituacaoID");
                m.MapRightKey("MotivoFiscalizacaoID");
            });
        }
    }
}