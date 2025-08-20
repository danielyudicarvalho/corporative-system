namespace Application.ViewModel.Reuniao.Incubencia.Decisao
{
    using System.Linq;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel.DataAnnotations;
    using Agenda.Visualizar;
    using Domain.Logic.ConstantTypes;
    using Base;
    public class FinalizarDecisaoReuniaoViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }
        public int ReuniaoID { get; set; }
        public VisualizarAgendaReuniaoViewModel Agenda { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoReuniao SituacaoValorID { get; set; }
        public List<int> DecisoesSelecionadas { get; set; } = new List<int>();
        public List<VisualizarDecisaoReuniaoViewModel> Decisoes { get; set; } = new List<VisualizarDecisaoReuniaoViewModel>();

    }
}
