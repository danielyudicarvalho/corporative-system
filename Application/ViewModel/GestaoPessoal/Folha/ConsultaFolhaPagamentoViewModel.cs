using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.GestaoPessoal.Folha
{
    public class ConsultaFolhaPagamentoViewModel : BaseViewModel
    {

        [Display(Name = "Código:")]
        public int? Codigo { get; set; }

        [Display(Name = "Situação")]
        public ESituacaoFolhaPagamento? SituacaoValorID { get; set; }

        [Display(Name = "Dt Inicial")]
        public DateTime? DataInicial { get; set; }

        [Display(Name = "Dt Final")]
        public DateTime? DataFinal { get; set; }

        public IEnumerable<FolhaPagamentoViewModel> FolhasPagamento { get; set; }

    }
}
