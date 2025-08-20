namespace Application.ViewModel.Reuniao.Votacao
{
    using System;
    using System.Web.Mvc;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Domain.Logic.ConstantTypes.Reuniao;
    using Visualizar;
    public class ColocarEmVotacaoReuniaoViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }

        [Display(Name = "Tipo da Votação:")]
        [Required(ErrorMessage = "Informe o tipo da votação!")]
        public ETipoVotacaoReuniao? TipoVotacaoValorID { get; set; } = ETipoVotacaoReuniao.Maioria_Simples;

        [Display(Name = "Grupo:")]
        [Required(ErrorMessage = "Selecione o grupo!")]
        public int? ItemGrupoID { get; set; }
        public List<SelectListItem> ItensGrupo { get; set; } = new List<SelectListItem>();
        public List<VisualizarReuniaoItemViewModel> ItensDoGrupo { get; set; } = new List<VisualizarReuniaoItemViewModel>();
        public List<int> ItensSelecionados { get; set; } = new List<int>();

    }
}
