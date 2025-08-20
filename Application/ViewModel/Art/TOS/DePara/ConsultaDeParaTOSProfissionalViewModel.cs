namespace Application.ViewModel.Art.TOS.DePara
{
    using Base;
    using System.Web.Mvc;
    using System.Collections.Generic;
    public class ConsultaDeParaTOSProfissionalViewModel : BaseViewModel
    {
        public string Pesquisa { get; set; }
        public IList<SelectListItem> Exibir { get; set; } = new List<SelectListItem>();
        public IEnumerable<ResultadoConsultaDeParaTOSProfissionalViewModel> TiposObraServicoArts { get; set; } = new List<ResultadoConsultaDeParaTOSProfissionalViewModel>();
    }
}