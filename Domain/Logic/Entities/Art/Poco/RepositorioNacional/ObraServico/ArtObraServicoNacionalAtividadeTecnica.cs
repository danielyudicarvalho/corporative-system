namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional.ObraServico
{
    public class ArtObraServicoNacionalAtividadeTecnica
    {
        public ArtObraServicoNacionalAtividadeTecnica(AtividadeTecnicaArt atividadeTecnicaArt)
        {
            quantidade = atividadeTecnicaArt.Quantidade ?? 0;
            nivelatuacao = atividadeTecnicaArt.NivelOperacaoArtID.HasValue ? new ArtNacionalNivelatuacao(atividadeTecnicaArt.NivelOperacaoArt) : new ArtNacionalNivelatuacao(atividadeTecnicaArt.TipoObraServicoArt.GrupoArt);

            atividadeprofissional = new ArtNacionalAtividadeProfissional(atividadeTecnicaArt.AtividadeArt);
            obraservico = new ArtNacionalObraServico(atividadeTecnicaArt.TipoObraServicoArt);

            if (atividadeTecnicaArt.TipoObraServicoArtComplemento != null)
                complemento = new ArtNacionalComplemento(atividadeTecnicaArt.TipoObraServicoArtComplemento);

            unidade = new ArtNacionalUnidade(atividadeTecnicaArt.UnidadeMedidaAtividadeArt);
        }

        public ArtNacionalNivelatuacao nivelatuacao { get; set; }
        public ArtNacionalAtividadeProfissional atividadeprofissional { get; set; }
        public ArtNacionalObraServico obraservico { get; set; }
        public ArtNacionalComplemento complemento { get; set; }
        public decimal quantidade { get; set; }
        public ArtNacionalUnidade unidade { get; set; }
    }
}