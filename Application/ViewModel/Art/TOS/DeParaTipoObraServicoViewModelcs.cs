namespace Application.ViewModel.Art.TOS
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Base;
    using System.ComponentModel.DataAnnotations;
    public class DeParaTipoObraServicoViewModelcs : BaseViewModel
    {
        public DeParaTipoObraServicoViewModelcs() {}

        public DeParaTipoObraServicoViewModelcs(List<SelectListItem> gruposCrea)
        {
            GruposCrea = gruposCrea;
            UtilizadoEmART = true;
        }

        public DeParaTipoObraServicoViewModelcs(List<SelectListItem> obrasServicos, List<SelectListItem> gruposAlvosTos)
        {
            ObrasServicos = obrasServicos;
            GruposAlvosTos = gruposAlvosTos;
        }

        [Display(Name = "Utilizados em ART?")]
        public bool UtilizadoEmART { get; set; }

        [Display(Name = "Grupo/SubGrupo:")]
        [Required(ErrorMessage = "Selecione Grupo/SubGrupo!")]
        public int? GrupoCreaID { get; set; }
        public List<SelectListItem> GruposCrea { get; set; }
        public List<SelectListItem> ObrasServicos { get; set; }
        public List<SelectListItem> GruposAlvosTos { get; set; }
    }
}
