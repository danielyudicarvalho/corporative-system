namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional.MultiplaMensal
{
    public class ArtMultiplaMensalNacionalAtividadeTecnica
    {
        public ArtMultiplaMensalNacionalAtividadeTecnica(AtividadeTecnicaArt atividadeTecnicaArt)
        {
            nivelatuacao = atividadeTecnicaArt.NivelOperacaoArtID.HasValue ? new ArtNacionalNivelatuacao(atividadeTecnicaArt.NivelOperacaoArt) : new ArtNacionalNivelatuacao(atividadeTecnicaArt.TipoObraServicoArt.GrupoArt);

            atividadeprofissional = new ArtNacionalAtividadeProfissional(atividadeTecnicaArt.AtividadeArt);
            obraservico = new ArtNacionalObraServico(atividadeTecnicaArt.TipoObraServicoArt);
        }

        public ArtNacionalNivelatuacao nivelatuacao { get; set; }
        public ArtNacionalAtividadeProfissional atividadeprofissional { get; set; }
        public ArtNacionalObraServico obraservico { get; set; }
    }
}