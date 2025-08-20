using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Application.ViewModel.Art.Cub
{
    public class AssociarCubAtividadeTipoObraServicoArtViewModel
    {
        public AssociarCubAtividadeTipoObraServicoArtViewModel()
        {
            NovosAssociar = new List<CubAtividadeTipoObraServicoArtViewModel>();
        }

        [Display(Name = "Atividade:")]
        [Required(ErrorMessage = "Informe a Atividade!")]
        public int AtividadeArtID { get; set; }
        public IEnumerable<SelectListItem> Atividades { get; set; }

        [Display(Name = "Grupo:")]
        [Required(ErrorMessage = "Informe o Grupo!")]
        public int? GrupoArtID { get; set; }
        public IEnumerable<SelectListItem> GruposArt { get; set; }

        [Display(Name = "Subgrupo:")]
        [Required(ErrorMessage = "Informe o Subgrupo!")]
        public int? SubGrupoArtID { get; set; }
        public IEnumerable<SelectListItem> SubGruposArt { get; set; }

        public List<CubAtividadeTipoObraServicoArtViewModel> NovosAssociar { get; set; }
        
    }
}
