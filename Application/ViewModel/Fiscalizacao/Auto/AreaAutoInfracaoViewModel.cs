namespace Application.ViewModel.Fiscalizacao.Auto
{
    using Administracao;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class AreaAutoInfracaoViewModel
    {
        public AreaAutoInfracaoViewModel()
        {
            AreaSelecionada = new List<int>();
            Areas = new List<AreaViewModel>();
        }

        public int AutoInfracaoID { get; set; }

        [Display(Name = "Nº AI:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Câmara:"), Required(ErrorMessage = "Informe ao meneos uma Câmara!")]
        public List<int> AreaSelecionada { get; set; }

        public IEnumerable<AreaViewModel> Areas { get; set; }
    }
}