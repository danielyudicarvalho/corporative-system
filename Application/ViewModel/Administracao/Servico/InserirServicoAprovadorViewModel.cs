namespace Application.ViewModel.Administracao.Servico
{
    using Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    public class InserirServicoAprovadorViewModel : BaseViewModel
    {
        public int ServicoID { get; set; }
        public bool EhTarefa { get; set; }

        [Display(Name = "Área:")]
        public string AreaServico { get; set; }

        [Display(Name = "Serviço:")]
        public string DescricaoServico { get; set; }

        [Display(Name = "Área:"), Required(ErrorMessage = "Selecione um área.")]
        public int? AreaID { get; set; }
        public List<SelectListItem> Areas { get; set; }

        [Display(Name = "Cargo:"), Required(ErrorMessage = "Selecione um cargo.")]
        public int? CargoID { get; set; }
        public List<SelectListItem> Cargos { get; set; }

        [Display(Name = "Ordem:"), Required(ErrorMessage = "Informe uma orgem.")]
        public int? Ordem { get; set; }

        public List<VisualizarServicoAprovadorViewModel> Aprovadores { get; set; } = new List<VisualizarServicoAprovadorViewModel>();

    }
}
