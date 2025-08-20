using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Atendimento;

namespace Application.ViewModel.DepartamentoAssessoriaTecnica.Processo
{
    public class AprovacaoAdReferendumViewModel
    {
        public int ProcessoID { get; set; }
        public Solicitacao Solicitacao { get; set; }        
        public int HistoricoRelatoID { get; set; }

        [Display(Name = "Situação:")]
        [Required(ErrorMessage = "Informe a Situação!")]
        public ESituacaoAprovacaoAdReferendum? SituacaoValorID { get; set; }

        [Display(Name = "Motivo:")]
        [StringLength(500, ErrorMessage = "Máximo 500 caracteres!")]
        [Required(ErrorMessage = "Informe o Motivo!")]
        public string Motivo { get; set; }

        [Display(Name = "Novo Relator:")]
        [Required(ErrorMessage = "Informe o Novo Relator!")]
        public int? PessoaAreaIDNovoRelator { get; set; }
        public List<SelectListItem> Pessoas { get; set; }
    }
}