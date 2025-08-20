namespace Application.ViewModel.Art.TOS.DePara
{
    using Domain.Logic.ConstantTypes;
    public class ResultadoConsultaDeParaTOSProfissionalViewModel
    {
        public int TipoObraServicoArtID { get; set; }
        public string TOSAntigaCONFEA { get; set; }
        public string NovaTOSCONFEA { get; set; }
        public ESituacaoTipoObraServicoArt SituacaoValorID { get; set; }
    }
}