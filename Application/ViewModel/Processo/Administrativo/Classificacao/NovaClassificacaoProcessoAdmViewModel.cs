using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;

namespace Application.ViewModel.Processo.Administrativo.Classificacao
{
    public class NovaClassificacaoProcessoAdmViewModel : BaseViewModel
    {
        public int ServicoID { get; set; }

        [Display(Name = "Descrição")]
        [Required(ErrorMessage = "Informe a Descrição.")]
        [StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Descricao { get; set; }
    }
}
