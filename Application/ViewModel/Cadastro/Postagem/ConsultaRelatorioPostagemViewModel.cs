using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes.Cadastro;

namespace Application.ViewModel.Cadastro.Postagem
{
    public class ConsultaRelatorioPostagemViewModel : BaseViewModel
    {
        [Display(Name = "Data Início Postagem:")]
        public DateTime? DataInicialPostagem { get; set; }
        [Display(Name = "Data Final Postagem:")]
        public DateTime? DataFinalPostagem { get; set; }

        [Display(Name = "Data Início Cadastro:")]
        public DateTime? DataInicialCadastro { get; set; }
        [Display(Name = "Data Final Cadastro:")]
        public DateTime? DataFinalCadastro { get; set; }

        [Display(Name = "Nº Relatório:")]
        public int? RelatorioPostagemID { get; set; }

        [Display(Name = "Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Nº AR:")]
        public string NumeroAR { get; set; }

        [Display(Name = "Origem:")]
        [Required(ErrorMessage = "Informe a origem da pesquisa!")]
        public EConsultaRelatorioPostagemOrigem?  Origem { get; set; }

        [Display(Name = "Área Postagem Processo:")]
        public int? AreaID { get; set; }
        public List<SelectListItem> Areas { get; set; }
        public List<ResultadoConsultaRelatorioPostagemViewModel> Relatorios { get; set; }
    }
}
