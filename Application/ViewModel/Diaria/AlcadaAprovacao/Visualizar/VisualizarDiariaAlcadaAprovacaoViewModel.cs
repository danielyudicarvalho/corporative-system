namespace Application.ViewModel.Diaria.AlcadaAprovacao.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarDiariaAlcadaAprovacaoViewModel : BaseViewModel
    {
        public int DiariaAlcadaAprovacaoID { get; set; }
        public bool PodeSerEditada { get; protected set; }
        public bool PodeSerCancelada { get; protected set; }
        public bool PodeSerAtivada { get; protected set; }
        public List<VisualizarDiariaAlcadaAprovacaoAprovadorViewModel> AprovadoresAtivos { get; set; } = new List<VisualizarDiariaAlcadaAprovacaoAprovadorViewModel>();
        public List<VisualizarDiariaAlcadaAprovacaoAprovadorViewModel> AprovadoresCancelados { get; set; } = new List<VisualizarDiariaAlcadaAprovacaoAprovadorViewModel>();

        [Display(Name = "Tipo Participação:")]
        public ETipoParticipacao TipoParticipacaoValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDiariaAlcadaAprovacao SituacaoValorID { get; set; }

        [Display(Name = "Área:")]
        public string Area { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }
    }
}