using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Atendimento;

namespace Application.ViewModel.DepartamentoAssessoriaTecnica.Processo
{
    public class RespostaRelatoCamaraViewModel
    {
        public RespostaRelatoCamaraViewModel()
        {
            Conselheiros = new List<SelectListItem>();
        }

        public int ProcessoID { get; set; }
        public Solicitacao Solicitacao { get; set; }
        public int HistoricoRelatoID { get; set; }
        public int AreaID { get; set; }

        [Display(Name = "Situação:"), Required(ErrorMessage = "Informe a Situação!")]
        public ESituacaoRelatoCamara? SituacaoValorID { get; set; }

        [Display(Name = "Motivo:"), StringLength(500, ErrorMessage = "Máximo 500 caracteres!"), Required(ErrorMessage = "Informe o Motivo!")]
        public string Motivo { get; set; }

        [Display(Name = "Conselheiro:"), Required(ErrorMessage = "Informe o Conselheiro!")]
        public int? PessoaAreaID { get; set; }
        public IEnumerable<SelectListItem> Conselheiros { get; set; }
    }
}