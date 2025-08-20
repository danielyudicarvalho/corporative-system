namespace Application.ViewModel.GestaoDocumento.Passo.PalavraChave
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class Passo3PalavraChaveGeDocViewModel : PassoGeDocViewModel
    {
        [Display(Name = "Palavra Chave:")]
        public int? GeDocPalavraChaveID { get; set; }
        public List<SelectListItem> PalavrasChaves { get; set; } = new List<SelectListItem>();

        public List<AdicionarPalavraChaveGeDocViewModel> Palavras { get; set; } = new List<AdicionarPalavraChaveGeDocViewModel>();
    }
}