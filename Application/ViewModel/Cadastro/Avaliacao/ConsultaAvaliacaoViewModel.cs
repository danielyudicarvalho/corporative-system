namespace Application.ViewModel.Cadastro.Avaliacao
{
    using Base;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using Domain.Logic.ConstantTypes;
    public class ConsultaAvaliacaoViewModel : BaseViewModel
    {
        [Display(Name = "Data Inicial:")]
        public DateTime? DataInicial { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Número da Avaliação:")]
        public int? AvaliacaoID { get; set; }

        [Display(Name = "Tipo:")]
        public ETipoAvaliacao? TipoAvaliacaoID { get; set; }

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoAvaliacao? SituacaoValorID { get; set; }


        [Display(Name = "Avaliador:")]
        public int? PessoaAvaliadorID { get; set; }
        public IList<SelectListItem> Avaliadores { get; set; } = new List<SelectListItem>();


        [Display(Name = "Avaliado:")]
        public int? PessoaAvaliadoID { get; set; }
        public IList<SelectListItem> Avaliados { get; set; } = new List<SelectListItem>();


        public IList<ResultadoConsultaAvaliacaoViewModel> Avaliacaos { get; set; }

        
        
    }
}
