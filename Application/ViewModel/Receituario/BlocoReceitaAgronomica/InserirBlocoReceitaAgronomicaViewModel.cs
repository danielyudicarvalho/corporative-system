namespace Application.ViewModel.Receituario.BlocoReceitaAgronomica
{
    using Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class InserirBlocoReceitaAgronomicaViewModel : BaseViewModel
    {
        public int BlocoReceitaAgronomicaID { get; set; }

        [Display(Name = "Profissional:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ProfissionalSistemaID { get; set; }
        public List<SelectListItem> Profissionais { get; set; } = new List<SelectListItem>();

        [Display(Name = "Número da ART:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string NumeroArt { get; set; }
    }
}