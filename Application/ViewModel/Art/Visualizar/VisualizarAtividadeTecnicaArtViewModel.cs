namespace Application.ViewModel.Art.Visualizar
{
    using Atividade;
    using TOS;

    public class VisualizarAtividadeTecnicaArtViewModel
    {
        public int AtividadeTecnicaArtID { get; set; }
        public int ArtID { get; set; }
        public int AtividadeArtID { get; set; }
        public int? TipoObraServicoArtID { get; set; }
        public int? TipoObraServicoComplementoArtID { get; set; }
        public int UnidadeMedidaAtividadeArtID { get; set; }
        public decimal? Quantidade { get; set; }
        public int? NivelOperacaoArtID { get; set; }

        //public  VisualizarArtViewModel Art { get; set; }
        public VisualizarTipoObraServicoArtViewModel TipoObraServicoArt { get; set; }
        public VisualizarTipoObraServicoArtViewModel TipoObraServicoArtComplemento { get; set; }
        public UnidadeAtividadeArtViewModel UnidadeMedidaAtividadeArt { get; set; }
        public AtividadeArtViewModel AtividadeArt { get; set; }
        public NivelOperacaoArtViewModel NivelOperacaoArt { get; set; }

        public bool GetHashCode(VisualizarAtividadeTecnicaArtViewModel obj)
        {
            if (!(obj is VisualizarAtividadeTecnicaArtViewModel atividadeTecnicaArt)) return false;

            return NivelOperacaoArtID == atividadeTecnicaArt.NivelOperacaoArtID
                && AtividadeArtID == atividadeTecnicaArt.AtividadeArtID
                && TipoObraServicoArtID == atividadeTecnicaArt.TipoObraServicoArtID
                && TipoObraServicoComplementoArtID == atividadeTecnicaArt.TipoObraServicoComplementoArtID
                && UnidadeMedidaAtividadeArtID == atividadeTecnicaArt.UnidadeMedidaAtividadeArtID
                && Quantidade == atividadeTecnicaArt.Quantidade;
        }
    }
}
