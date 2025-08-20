namespace Application.ViewModel.Reuniao.Votacao
{
    using Agenda.Visualizar;
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Visualizar;

    public class PainelVerificacaoQuorumVotacaoViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }
        public ESituacaoReuniao SituacaoValorID { get; set; }
        public VisualizarAgendaReuniaoViewModel Agenda { get; set; }
        public VisualizarReuniaoVotacaoViewModel Votacao { get; set; }
        public VisualizarReuniaoVotacaoParticipanteViewModel Presidente { get; set; }

        [Display(Name = "Quantidade Necessária Quórum:")]
        public int QuantidadeQuorum { get; set; }

        public List<VisualizarReuniaoVotacaoItemViewModel> ItensVotacao { get; set; } = new List<VisualizarReuniaoVotacaoItemViewModel>();
        public List<VisualizarReuniaoVotacaoParticipanteViewModel> ParticipantesVotacao { get; set; } = new List<VisualizarReuniaoVotacaoParticipanteViewModel>();
        public List<VisualizarReuniaoParticipanteViewModel> Participantes { get; set; } = new List<VisualizarReuniaoParticipanteViewModel>();
    }
}