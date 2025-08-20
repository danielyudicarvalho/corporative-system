using System.ComponentModel.DataAnnotations;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Atendimento;

namespace Application.ViewModel.DepartamentoAssessoriaTecnica.Processo
{
    public class RespostaRelatoPlenarioViewModel
    {
        public int ProcessoID { get; set; }
        public Solicitacao Solicitacao { get; set; }

        [Display(Name = "Situação:"), Required(ErrorMessage = "Informe a Situação!")]
        public ESituacaoRelatoPlenario? SituacaoValorID { get; set; }

        [Display(Name = "Motivo:"), StringLength(500, ErrorMessage = "Máximo 500 caracteres!")]
        public string Motivo { get; set; }
    }
}