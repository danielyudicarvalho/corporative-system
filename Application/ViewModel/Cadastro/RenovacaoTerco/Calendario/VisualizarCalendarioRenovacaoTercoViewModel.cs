namespace Application.ViewModel.Cadastro.RenovacaoTerco.Calendario
{
    using Base;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarCalendarioRenovacaoTercoViewModel : BaseViewModel
    {
        public int CalendarioRenovacaoTercoID { get; set; }

        [Display(Name = "Data Início:")]
        public DateTime DataInicio { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime DataFim { get; set; }

        [Display(Name = "Tipo:")]
        public ETipoRenovacaoTerco TipoOpcaoValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacao SituacaoValorID { get; set; }

        [Display(Name = "Exercício Quitação Anuidade:")]
        public int ExercicioQuitacaoAnuidade { get; set; }

        [Display(Name = "Data Limite Quitação Anuidade:")]
        public DateTime DataLimiteQuitacaoAnuidade { get; set; }

        [Display(Name = "Data Início Mandato:")]
        public DateTime? DataInicioMandato { get; set; }

        [Display(Name = "Data Final Mandato:")]
        public DateTime? DataFimMandato { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }

        public List<VisualizarProfissionalTituloRenovacaoTercoViewModel> Titulos { get; set; } = new List<VisualizarProfissionalTituloRenovacaoTercoViewModel>();
        public List<VisualizarEntidadeClasseCalendarioRenovacaoTercoViewModel> EntidadesDeClasseAtivas { get; set; } = new List<VisualizarEntidadeClasseCalendarioRenovacaoTercoViewModel>();
        public List<VisualizarEntidadeClasseCalendarioRenovacaoTercoViewModel> EntidadesDeClasseCanceladas { get; set; } = new List<VisualizarEntidadeClasseCalendarioRenovacaoTercoViewModel>();

        public override string ToString()
        {
            return $"{TipoOpcaoValorID.Descricao()} período {DataInicio.ToShortDateString()} a {DataFim.ToShortDateString()}.";
        }
    }
}