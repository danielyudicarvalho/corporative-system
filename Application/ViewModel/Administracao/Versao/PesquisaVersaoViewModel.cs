using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Administracao;

namespace Application.ViewModel.Administracao.Versao
{
    public class PesquisaVersaoViewModel : BaseViewModel
    {
        [Display(Name = "Data Inicial:")]
        public DateTime? DataInicial { get; set; }
       
        [Display(Name = "Data Final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Versão:")]
        public string NomeVersao { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoVersao? SituacaoValorID { get; set; }

        [Display(Name = "Tipo da versão:")]
        public ETipoVersao? TipoVersaoValorID { get; set; }

        public IEnumerable<VisualizarVersaoViewModel> Versoes { get; set; }
       
    }
}