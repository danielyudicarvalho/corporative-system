namespace Application.ViewModel.Reuniao.Votacao.Visualizar
{
    using Agenda.Visualizar;
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    public class VisualizarReuniaoViewModel : BaseViewModel
    {
        private bool exibirAcoes = true;
        public int ReuniaoID { get; set; }
        public Guid Codigo { get; set; }
        public int? ProcessoAdministrativoID { get; set; }
        public int ReuniaoPautaID { get; set; }
        public bool PodeSerCancelada { get; protected set; }
        public bool PodeSerEncerrada { get; protected set; }
        public bool PodeIniciarVerificacaoQuorum { get; protected set; }
        public bool PodeEncerrarVerificacaoQuorum { get; protected set; }
        public bool PodeIniciarVotacao { get; protected set; }
        public bool PodeVotar { get; protected set; }
        public bool PodePresidenteVotar { get; protected set; }
        public bool PodeColocarItensEmVotacao { get; protected set; }
        public bool PossuiItemAguardandoVotacaoOuEmVotacao { get; protected set; }
        public bool ExibirAcoes => exibirAcoes && !PossuiItemAguardandoVotacaoOuEmVotacao;

        public VisualizarAgendaReuniaoViewModel Agenda { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoReuniao SituacaoValorID { get; set; }

        [Display(Name = "Quantidade Necessária Quórum:")]
        public int QuantidadeQuorum { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }

        public List<VisualizarReuniaoItemViewModel> Itens { get; set; } = new List<VisualizarReuniaoItemViewModel>();
        public List<VisualizarReuniaoSituacaoViewModel> Situacoes { get; set; } = new List<VisualizarReuniaoSituacaoViewModel>();
        public List<VisualizarReuniaoParticipanteViewModel> Participantes { get; set; } = new List<VisualizarReuniaoParticipanteViewModel>();
        public List<VisualizarReuniaoVotacaoViewModel> Votacoes { get; set; } = new List<VisualizarReuniaoVotacaoViewModel>();

        public void NaoExibirAsAcoes()
        {
            exibirAcoes = false;
        }
    }
}