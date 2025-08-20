using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Cadastro.Convenio
{
    public class FinalizarConvenioViewModel
    {
        public Domain.Logic.Entities.Cadastro.Convenio Convenio { get; set; }

        public int ConvenioID { get; set; }

        [Display(Name = "Data de Final:")]
        [Required(ErrorMessage = "Informe a Data de Final do convênio.")]
        public string DataFinalizar { get; set; }

    }
}
