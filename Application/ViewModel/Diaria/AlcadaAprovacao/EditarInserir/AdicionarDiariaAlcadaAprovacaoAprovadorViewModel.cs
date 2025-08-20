namespace Application.ViewModel.Diaria.AlcadaAprovacao.EditarInserir
{
    using Administracao;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class AdicionarDiariaAlcadaAprovacaoAprovadorViewModel
    {
        [Display(Name = "Área:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? AreaID { get; set; }
        public List<AreaViewModel> Areas { get; set; } = new List<AreaViewModel>();

        [Display(Name = "Cargo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? CargoID { get; set; }

        [Display(Name = "Ordem:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? Ordem { get; set; }
    }
}