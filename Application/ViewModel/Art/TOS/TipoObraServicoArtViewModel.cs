namespace Application.ViewModel.Art.TOS
{
    using Administracao;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class TipoObraServicoArtViewModel
    {
        public TipoObraServicoArtViewModel()
        {
            Grupos = new List<SelectListItem>();
            SubGruposArt = new List<SelectListItem>();
            Tipos = new List<SelectListItem>();
            Camaras = new List<AreaViewModel>();
        }

        public int TipoObraServicoArtID { get; set; }

        [Display(Name = "Grupo:"), Required(ErrorMessage = "Informe o Grupo.")]
        public int? GrupoAuxArtID { get; set; }
        public IEnumerable<SelectListItem> Grupos { get; set; }

        [Display(Name = "Subgrupo:"), Required(ErrorMessage = "Informe o Subgrupo.")]
        public int? GrupoArtID { get; set; }
        public IEnumerable<SelectListItem> SubGruposArt { get; set; }

        [StringLength(500, ErrorMessage = "Máximo 500 caracteres!"), Required(ErrorMessage = "Informe a descrição!"), Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Display(Name = "Obra/Serviço:")]
        public int? TipoObraServicoArtPaiID { get; set; }
        public IEnumerable<SelectListItem> Tipos { get; set; }

        [StringLength(100, ErrorMessage = "Máximo 100 caracteres!"), Required(ErrorMessage = "Informe o número da decisão!"), Display(Name = "Número da decisão:")]
        public string NumeroDecisao { get; set; }

        [Required(ErrorMessage = "Informe a Câmara!"), Display(Name = "Câmara:")]
        public int? AreaID { get; set; }
        public List<AreaViewModel> Camaras { get; set; }
    }
}