namespace Application.ViewModel.Art.Emissao.AtividadeTecnica
{
    using Base;

    public class AtividadeTecnicaArtViewModel : BaseViewModel
    {
        public int AtividadeTecnicaArtID { get; set; }
        public int ArtID { get; set; }
        public int AtividadeArtID { get; set; }
        public int? TipoObraServicoArtID { get; set; }
        public int? TipoObraServicoComplementoArtID { get; set; }
        public int UnidadeMedidaAtividadeArtID { get; set; }
        public decimal? Quantidade { get; set; }
        public int? CubAtividadeTipoObraServicoArtID { get; set; }
        public int? NivelOperacaoArtID { get; set; }
        public string DescricaoObraServico { get; set; }
        public bool DeveCalcularCub { get; set; }
        public string UnidadeMedidaAtividadeArt { get; set; }
        public string SiglaUnidadeMedidaAtividadeArt { get; set; }
        public string NivelOperacaoArt { get; set; }

        public string NovoAtividade { get; set; }
        public string NovaDescricaoObraServico { get; set; }
        public string NovaUnidadeMedidaAtividadeArt { get; set; }

        public string ObterDescricaoNovaAtividade()
        {
            return !string.IsNullOrEmpty(NovoAtividade) ? NovoAtividade : "Sem correspondente";
        }

        public string ObterDescricaoNovaObraServico()
        {
            return !string.IsNullOrEmpty(NovaDescricaoObraServico) ? NovaDescricaoObraServico  : TipoObraServicoArtID.HasValue ? "Sem correspondente" : null;
        }

        public string ObterDescricaoNovaUnidadeMedida()
        {
            return !string.IsNullOrEmpty(NovaUnidadeMedidaAtividadeArt) ? NovaUnidadeMedidaAtividadeArt : "Sem correspondente";
        }
    }
}