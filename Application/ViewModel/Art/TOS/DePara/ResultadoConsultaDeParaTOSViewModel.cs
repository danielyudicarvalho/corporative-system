namespace Application.ViewModel.Art.TOS.DePara
{
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;

    public class ResultadoConsultaDeParaTOSViewModel
    {
        public int TipoObraServicoArtID { get; set; }
        public bool PodeCancelarDePara { get; internal set; }
        public string TOSAntigaCONFEA { get; set; }
        public string NovaTOSCONFEA { get; set; }
        public ESituacaoTipoObraServicoArt SituacaoValorID { get; set; }

        public List<ResultadoConsultaDeParaTOSHistoricoViewModel> Historicos { get; set; } = new List<ResultadoConsultaDeParaTOSHistoricoViewModel>();
    }
}