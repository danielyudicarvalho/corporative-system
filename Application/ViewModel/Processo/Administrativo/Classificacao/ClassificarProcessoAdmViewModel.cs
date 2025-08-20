using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;

namespace Application.ViewModel.Processo.Administrativo.Classificacao
{
    public class ClassificarProcessoAdmViewModel : BaseViewModel
    {
        public int ProcessoAdministrativoID { get; set; }

        [Display(Name = "Classificação:")]
        public int? ClassificacaoProcessoAdmID { get; set; }
        
    }
}
