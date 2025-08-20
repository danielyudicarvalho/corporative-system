using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Application.ViewModel.Fiscalizacao.FichaVisita.Analise
{
    public class AnalisarConclusaoFichaVisitaViewModel : BaseViewModel 
    {
        public int FichaVisitaID { get; set; }

        [Display(Name = "Aprova a conclusão da FV?"), Required(ErrorMessage = "Campo Obrigatório!")]
        public EBoleano? Decisao { get; set; }

        [Display(Name = "Motivos:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public List<int> MotivosIds { get; set; } = new List<int>();        
        public IList<SelectListItem> Motivos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Justificativa:"), StringLength(80, ErrorMessage = "Máximo 80 caracteres!")]
        [Required(ErrorMessage = "Campo Obrigatório!")]
        public string Justificativa { get; set; }
    }
}
