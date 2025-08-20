using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Cadastro.PJ;

namespace Mapping.Logic.Modules.Cadastro
{
    public class NaturezaJuridicaMap : EntityTypeConfiguration<NaturezaJuridica>
    {
        public NaturezaJuridicaMap()
        {
            ToTable("NaturezaJuridica", "dbo");

            // Primary Key
            this.HasKey(t => t.NaturezaJuridicaID);

            this.Property(t => t.Codigo)
                .IsRequired();

            this.Property(t => t.Nome)
                .IsRequired()
                .HasMaxLength(156);

            this.Property(t => t.GrupoNaturezaValorID)
                .IsRequired();

            this.HasMany(t => t.Qualificacoes)
                .WithMany(t => t.Naturezas)
                .Map(m =>
                {
                    m.ToTable("NaturezaJuridicaQualificacao");
                    m.MapLeftKey("NaturezaJuridicaID");
                    m.MapRightKey("QualificacaoPJID");
                });
        }
    }
}
