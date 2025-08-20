namespace Mapping.Logic.Modules.Fiscalizacao
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Fiscalizacao;

    public class TipoCedulaRuralMap : EntityTypeConfiguration<TipoFinalidade>
    {
        public TipoCedulaRuralMap()
        {
            HasKey(t => t.TipoFinalidadeID);
            Property(t => t.Descricao).HasMaxLength(200).IsRequired();
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None).IsRequired();

            ToTable("TipoFinalidade", "dbo");
            Property(t => t.TipoFinalidadeID).HasColumnName("TipoFinalidadeID");
            Property(t => t.Descricao).HasColumnName("Descricao");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID");
        }
    }
}