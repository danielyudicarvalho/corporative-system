using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Tarefa;

namespace Application.ViewModel.Tarefa.Classificacao
{
    public class TarefaClassificacaoViewModel : BaseViewModel
    {
        public int ClassificacaoTarefaID { get; set; }
        [Display(Name = "Classificação:")]
        [Required(ErrorMessage = "Informe a Classificação!")]
        public ETipoClassificacaoTarefa? TarefaTipoValorID { get; set; }
        [Display(Name = "Sprint:")]
        [Required(ErrorMessage = "Informe o Sprint!")]
        public int? Sprint { get; set; }

        [Display(Name = "Situação:")]
        [Required(ErrorMessage = "Informe a Situação!")]
        public ESituacaoClassificacaoTarefa? SituacaoClassificacaoValorID { get; set; }

        [Display(Name = "Usuário:")]
        [Required(ErrorMessage = "Informe o Usuário Responsável!")]
        public int? UsuarioResponsavelID { get; set; }
    }
}
