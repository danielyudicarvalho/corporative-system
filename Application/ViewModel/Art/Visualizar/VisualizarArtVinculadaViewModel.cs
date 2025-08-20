namespace Application.ViewModel.Art.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;

    public class VisualizarArtVinculadaViewModel
    {
        public string NumeroArtFormatado { get; set; }
        public ESituacaoART SituacaoValorID { get; set; }
        public ETipoVinculoParticipacaoTecnica? TipoVinculoParticipacaoTecnicaValorID { get; set; }
        public ETipoParticipacaoTecnica? TipoParticipacaoTecnicaValorID { get; set; }
        public string RnpProfissional { get; set; }
        public string NomeProfissional { get; set; }
        public string NumeroRegistroProfissional { get; set; }
    }
}
