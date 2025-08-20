namespace Application.ViewModel.Administracao.Servico
{
    using System.Web.Mvc;
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    public class PesquisaServicoViewModel : BaseViewModel
    {
        [Display(Name = "Área:")]
        public int? AreaID { get; set; }
        public List<SelectListItem> Areas { get; set; }

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoPesquisa? SituacaoValorID { get; set; }

        [Display(Name = "Pertence ao catálogo de tarefa?")]
        public EBoleano? EhTarefa { get; set; }
        public List<ResultadoPesquisaServicoViewModel> Servicos { get; set; } = new List<ResultadoPesquisaServicoViewModel>();
    }
}