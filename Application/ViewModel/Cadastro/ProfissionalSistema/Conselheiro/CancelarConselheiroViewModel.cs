namespace Application.ViewModel.Cadastro.ProfissionalSistema.Conselheiro
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class CancelarConselheiroViewModel
    {
        public int ProfissionalSistemaConselheiroID { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? MotivoID { get; set; }
        public List<SelectListItem> Motivos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!"), AllowHtml]
        public string Justificativa { get; set; }
    }
}