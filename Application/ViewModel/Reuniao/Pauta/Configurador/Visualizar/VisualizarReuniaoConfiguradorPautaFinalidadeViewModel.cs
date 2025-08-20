namespace Application.ViewModel.Reuniao.Pauta.Configurador.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarReuniaoConfiguradorPautaFinalidadeViewModel : BaseViewModel
    {
        [Display(Name = "Finalidade:")]
        public EFinalidadeReuniao FinalidadeValorID { get; set; }

        public List<VisualizarReuniaoConfiguradorPautaViewModel> Configuradores { get; set; } = new List<VisualizarReuniaoConfiguradorPautaViewModel>();
    }
}