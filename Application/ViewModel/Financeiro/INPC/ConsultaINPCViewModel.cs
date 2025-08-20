using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Financeiro.INPC
{
    [Serializable]
    public class ConsultaINPCViewModel : BaseViewModel
    {
        [Display(Name = "Ano Referência:")]
        public int? AnoReferencia { get; set; }
        public List<SelectListItem> Anos { get; set; }

        [Display(Name = "Mês Referência:")]
        public int? MesReferencia { get; set; }
        public EMes EMes { get; set; }
        
        [Display(Name = "Situação:")]
        public ESituacaoINPC? SituacaoValorID { get; set; }
        
        public IQueryable<Domain.Logic.Entities.Financeiro.INPC> INPCs { get; set; }
    }
}