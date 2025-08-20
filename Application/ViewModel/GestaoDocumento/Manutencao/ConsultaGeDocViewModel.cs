namespace Application.ViewModel.GestaoDocumento.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class ConsultaGeDocViewModel : BaseViewModel
    {
        [Display(Name = "Área:")]
        public int? AreaID { get; set; }
        public List<SelectListItem> Areas { get; set; }

        [Display(Name = "Serviço:")]
        public int? ServicoID { get; set; }
        public List<SelectListItem> Servicos { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoGeDoc? SituacaoValorID { get; set; }

        [Display(Name = "Data Início:")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data Fim:")]
        public DateTime? DataFim { get; set; }

        [Display(Name = "Versão:"), Range(0, 999999, ErrorMessage = "Intervalo válido de 0 a 999999!")]
        public int? Versao { get; set; }

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Display(Name = "Palavra Chave:")]
        public string PalavraChave { get; set; }

        public IList<ResultadoConsultaGeDocViewModel> Docs { get; set; } = new List<ResultadoConsultaGeDocViewModel>();
    }
}