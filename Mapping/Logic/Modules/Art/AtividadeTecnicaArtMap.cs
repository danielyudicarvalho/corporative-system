namespace Mapping.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art;
    using System.Data.Entity.ModelConfiguration;

    public class AtividadeTecnicaArtMap : EntityTypeConfiguration<AtividadeTecnicaArt>
    {
        public AtividadeTecnicaArtMap()
        {
            HasKey(t => t.AtividadeTecnicaArtID);

            Property(t => t.Quantidade).IsOptional().HasPrecision(18, 4);

            ToTable("AtividadeTecnicaArt");

            Ignore(x => x.Excluir);

            HasRequired(x => x.TipoObraServicoArt).WithMany(t => t.AtividadesTecnicasArt).HasForeignKey(x => x.TipoObraServicoArtID);
            HasRequired(x => x.UnidadeMedidaAtividadeArt).WithMany().HasForeignKey(x => x.UnidadeMedidaAtividadeArtID);
            HasRequired(t => t.AtividadeArt).WithMany(t => t.AtividadesTecnicasArt).HasForeignKey(t => t.AtividadeArtID);
            HasRequired(x => x.Art).WithMany(t => t.AtividadesTecnicas).HasForeignKey(x => x.ArtID);
            HasOptional(x => x.TipoObraServicoArtComplemento).WithMany(t => t.AtividadesTecnicasArtComplemento).HasForeignKey(x => x.TipoObraServicoComplementoArtID);
            HasOptional(x => x.CubAtividadeTipoObraServicoArt).WithMany().HasForeignKey(x => x.CubAtividadeTipoObraServicoArtID);
            HasOptional(x => x.NivelOperacaoArt).WithMany().HasForeignKey(x => x.NivelOperacaoArtID);
        }
    }
}