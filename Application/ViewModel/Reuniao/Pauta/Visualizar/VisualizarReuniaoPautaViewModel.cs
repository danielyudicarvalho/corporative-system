namespace Application.ViewModel.Reuniao.Pauta.Visualizar
{
    using Agenda.Visualizar;
    using Base;
    using Convocacao;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using ViewModel.Reuniao.Votacao.Visualizar;

    public class VisualizarReuniaoPautaViewModel : BaseViewModel
    {
        public int ReuniaoPautaID { get; set; }
        public int AgendaReuniaoID { get; set; }
        public int? ReuniaoConvocacaoValidaID { get; set; }
        public int? ReuniaoValidaID { get; set; }
        public bool PodeGerarConvocacao { get; protected set; }
        public bool PodeAdicionarConvocado { get; protected set; }
        public bool PodeIniciarReuniao { get; protected set; }
        public bool PossuiReuniao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public VisualizarAgendaReuniaoViewModel Agenda { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoReuniaoPauta SituacaoValorID { get; set; }

        public bool EstaAtivo => SituacaoValorID == ESituacaoReuniaoPauta.ATIVA;

        public IList<VisualizarReuniaoPautaItemViewModel> Itens { get; set; } = new List<VisualizarReuniaoPautaItemViewModel>();
        public IList<VisualizarReuniaoConvocacaoViewModel> Convocacoes { get; set; } = new List<VisualizarReuniaoConvocacaoViewModel>();
        public IList<VisualizarReuniaoViewModel> Reunioes { get; set; } = new List<VisualizarReuniaoViewModel>();
    }
}