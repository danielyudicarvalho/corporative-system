namespace Application.ViewModel.Diaria.Solicitacao.Passo
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class Passo5AlcadaAprovacaoViewModel : PassoSolicitacaoDiariaViewModel
    {
        [Display(Name = "Alçada de Aprovação:")]
        [Required(ErrorMessage = "Informe a Alçada de Aprovação!")]
        public int? DiariaAlcadaAprovacaoID { get; set; }
        public int PessoaFisicaID { get; set; }
        public IList<SelectListItem> Alcadas { get; set; } = new List<SelectListItem>();
    }
}