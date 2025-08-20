namespace Application.ViewModel.Art.TOS
{
    using Administracao;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class GrupoArtViewModel
    {
        public GrupoArtViewModel()
        {
            GruposArt = new List<SelectListItem>();
            Camaras = new List<AreaViewModel>();
        }

        public int GrupoArtID { get; set; }

        [Display(Name = "Grupo:")]
        public int? GrupoArtPaiID { get; set; }
        public IEnumerable<SelectListItem> GruposArt { get; set; }

        [StringLength(256, ErrorMessage = "Máximo 256 caracteres!"), Required(ErrorMessage = "Informe a descrição!"), Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Required(ErrorMessage = "Informe a Câmara!"), Display(Name = "Câmara:")]
        public int? AreaID { get; set; }
        public List<AreaViewModel> Camaras { get; set; }

        [StringLength(100, ErrorMessage = "Máximo 100 caracteres!"), Required(ErrorMessage = "Informe o número da decisão!"), Display(Name = "Número da decisão:")]
        public string NumeroDecisao { get; set; }
    }
}