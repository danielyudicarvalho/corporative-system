namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional.CargoFuncao
{
    public class ArtCargoFuncaoNacionalAtividadeTecnica
    {
        public ArtCargoFuncaoNacionalAtividadeTecnica(AtividadeTecnicaArt atividadeTecnicaArt)
        {
            quantidade = atividadeTecnicaArt.Quantidade ?? 0;
            unidade = new ArtNacionalUnidade(atividadeTecnicaArt.UnidadeMedidaAtividadeArt);
            atividadeprofissional = new ArtNacionalAtividadeProfissional(atividadeTecnicaArt.AtividadeArt);
        }

        public ArtNacionalAtividadeProfissional atividadeprofissional { get; set; }
        public decimal quantidade { get; set; }
        public ArtNacionalUnidade unidade { get; set; }
    }
}