namespace Application.ViewModel.Reuniao.Agenda.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Pauta.Visualizar;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarAgendaReuniaoViewModel : BaseViewModel
    {
        public int AgendaReuniaoID { get; set; }

        [Display(Name = "Finalidade:")]
        public EFinalidadeReuniao FinalidadeValorID { get; set; }

        [Display(Name = "Área:")]
        public string Area { get; set; }
        public int? AreaID { get; set; }

        [Display(Name = "Tipo:")]
        public ETipoReuniao? TipoReuniaoValorID { get; set; }

        [Display(Name = "Número:")]
        public string Numero { get; set; }

        [Display(Name = "Exercício:")]
        public int? Exercicio { get; set; }

        [Display(Name = "Data de Início:")]
        public DateTime DataHoraInicio { get; set; }

        [Display(Name = "Data de Término:")]
        public DateTime DataHoraPrevisaoFim { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoAgendaReuniao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public bool PodeGerarPauta { get; protected set; }
        public int? ReuniaoPautaIDAtiva { get; protected set; }

        public List<AgendaReuniaoHistoricoViewModel> Historicos { get; set; } = new List<AgendaReuniaoHistoricoViewModel>();

        public IList<VisualizarReuniaoPautaCanceladaViewModel> PautasCanceladas = new List<VisualizarReuniaoPautaCanceladaViewModel>();
    }
}