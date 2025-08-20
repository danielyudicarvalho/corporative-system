using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.DepartamentoAssessoriaTecnica.Processo
{
    public class TransferirRelatoViewModel : ProcessoViewModel
    {
        public TransferirRelatoViewModel()
        {
            Relatores = new List<HistoricoRelatoViewModel>();
        }

        [Display(Name = "Relator Atual:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int AreaResponsavelProcessoID { get; set; }

        [Display(Name = "Novo Relator:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? NovoRelatorID { get; set; }

        public List<HistoricoRelatoViewModel> Relatores { get; set; }
    }
}
