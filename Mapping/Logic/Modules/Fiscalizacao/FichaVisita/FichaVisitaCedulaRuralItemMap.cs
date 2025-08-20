using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Fiscalizacao.FichaVisita;

namespace Mapping.Logic.Modules.Fiscalizacao.FichaVisita
{
    public class FichaVisitaCedulaRuralItemMap : EntityTypeConfiguration<FichaVisitaCedulaRuralItem>
    {
        public FichaVisitaCedulaRuralItemMap()
        {
            HasKey(t => t.FichaVisitaCedulaRuralItemID);

            Property(t => t.Descricao).HasMaxLength(250);

            ToTable("FichaVisitaCedulaRuralItem", "dbo");
            Property(t => t.FichaVisitaCedulaRuralItemID).HasColumnName("FichaVisitaCedulaRuralItemID");
            Property(t => t.FichaVisitaID).HasColumnName("FichaVisitaID");
            Property(t => t.TipoFinalidadeID).HasColumnName("TipoFinalidadeID");
            Property(t => t.TipoServicoFinalidadeID).HasColumnName("TipoServicoFinalidadeID");
            Property(t => t.CulturaID).HasColumnName("CulturaID");
            Property(t => t.TipoDescricaoValorID).HasColumnName("TipoDescricaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.Descricao).HasColumnName("Descricao");
            Property(t => t.Area).HasColumnName("Area");
            Property(t => t.UnidadeMedidaID).HasColumnName("UnidadeMedidaID");

            HasRequired(x => x.FichaVisita).WithMany(x => x.ItensCedulaRural).HasForeignKey(x => x.FichaVisitaID);
            HasRequired(x => x.TipoFinalidade).WithMany().HasForeignKey(x => x.TipoFinalidadeID);
            HasOptional(x => x.TipoServicoFinalidade).WithMany().HasForeignKey(x => x.TipoServicoFinalidadeID);
            HasOptional(x => x.Cultura).WithMany().HasForeignKey(x => x.CulturaID);
            HasOptional(x => x.UnidadeMedida).WithMany().HasForeignKey(x => x.UnidadeMedidaID);
        }
    }
}