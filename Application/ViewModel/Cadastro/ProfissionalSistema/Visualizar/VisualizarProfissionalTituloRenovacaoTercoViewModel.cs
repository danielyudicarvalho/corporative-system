namespace Application.ViewModel.Cadastro.ProfissionalSistema.Visualizar
{
    using Application.ViewModel.Cadastro.RenovacaoTerco.Calendario;
    using RenovacaoTerco.OpcaoProfissionalRenovacaoTerco;
    using System;
    using System.Collections.Generic;

    public class VisualizarProfissionalTituloRenovacaoTercoViewModel
    {
        public string TituloProfissional { get; set; }
        public int Exercicio { get; set; }
        public DateTime DataPagamentoAnuidade { get; set; }

        public List<VisualizarCalendarioRenovacaoTercoViewModel> Calendarios { get; set; } = new List<VisualizarCalendarioRenovacaoTercoViewModel>();
        public List<VisualizarOpcaoProfissionalRenovacaoTercoRealizadaViewModel> Opcoes { get; set; } = new List<VisualizarOpcaoProfissionalRenovacaoTercoRealizadaViewModel>();
    }
}