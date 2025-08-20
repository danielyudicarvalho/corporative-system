namespace Application.ViewModel.Cadastro.Estrutura.Visualizar
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Domain.Logic.ConstantTypes;
    public class VisualizarEstruturaBasicaViewModel : BaseViewModel
    {
        public int EstruturaBasicaID { get; set; }
        public int AreaID { get; set; }
        public int CalendarioID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoEstruturaBasica SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Área:")]
        public string Area { get; set; }
        [Display(Name = "Calendário:")]
        public string Calendario { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }

        public IList<VisualizarEstruturaBasicaPessoaViewModel> IntegrantesAtivos = new List<VisualizarEstruturaBasicaPessoaViewModel>();

        public IList<VisualizarEstruturaBasicaPessoaViewModel> IntegrantesFinalizados = new List<VisualizarEstruturaBasicaPessoaViewModel>();


    }
}
