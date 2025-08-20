namespace Mapping.Logic.Modules.Fiscalizacao
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Fiscalizacao;

    public class TipoFinalidadeCedulaRuralMap : EntityTypeConfiguration<TipoServicoFinalidade>
    {
        public TipoFinalidadeCedulaRuralMap()
        {
            HasKey(t => t.TipoServicoFinalidadeID);

            Property(t => t.Descricao).HasMaxLength(200).IsRequired();
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None).IsRequired();

            ToTable("TipoServicoFinalidade", "dbo");
            Property(t => t.TipoServicoFinalidadeID).HasColumnName("TipoServicoFinalidadeID");
            Property(t => t.TipoFinalidadeID).HasColumnName("TipoFinalidadeID");
            Property(t => t.Descricao).HasColumnName("Descricao");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID");

            HasRequired(x => x.TipoFinalidade).WithMany().HasForeignKey(x => x.TipoFinalidadeID);
        }
    }
}