using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Application.ViewModel.Base;

namespace Application.ViewModel.Art.Cub
{
    public class PesquisaCubAtividadeTipoObraServicoArtViewModel : BaseViewModel
    {
        [Display(Name = "Atividade:")]
        public int? AtividadeArtID { get; set; }
        public IEnumerable<SelectListItem> Atividades { get; set; }

        [Display(Name = "Obra/Serviço:")]
        public int? TipoObraServicoArtID { get; set; }

        public List<CubAtividadeTipoObraServicoArtViewModel> Lista { get; set; }

    }
}
