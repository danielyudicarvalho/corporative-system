namespace Application.ViewModel.Cadastro.Estrutura.Manutencao
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using Base;
    using Domain.Logic.ConstantTypes;
    public class ConsultaEstruturaBasicaViewModel : BaseViewModel
    {
        [Display(Name = "CPF:")]
        public string CPF { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Área:")]
        public int? AreaID { get; set; }
        public IList<SelectListItem> Areas { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoEstruturaBasica? SituacaoValorID { get; set; }

        [Display(Name = "Data de início:")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data de término:")]
        public DateTime? DataFim { get; set; }

        [Display(Name = "Cargo:")]
        public int? CargoID { get; set; }
        public IList<SelectListItem> Cargos { get; set; } = new List<SelectListItem>();


        public IList<ResultadoConsultaEstruturaBasicaViewModel> Estruturas = new List<ResultadoConsultaEstruturaBasicaViewModel>();
    }
}
