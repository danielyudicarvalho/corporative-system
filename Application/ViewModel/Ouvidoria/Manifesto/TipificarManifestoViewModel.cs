namespace Application.ViewModel.Ouvidoria.Manifesto
{
    using Base;
    using Manutencao;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class TipificarManifestoViewModel : BaseViewModel
    {
        public ConsultaManifestoViewModel ConsultaManifestoViewModel { get; set; }
        public int ManifestoID { get; set; }

        [Display(Name = "Nº do Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Tipo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ManifestoTipoID { get; set; }
        public List<SelectListItem> ManifestoTipos { get; set; } = new List<SelectListItem>();
    }
}