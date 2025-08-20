namespace Application.ViewModel.Administracao.Area.Visualizar
{
    using System.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using Base;
    using Domain.Logic.ConstantTypes;
    public class VisualizarAreaViewModel : BaseViewModel
    {
        public int AreaID { get; set; }

        [Display(Name = "Sigla:")]
        public string Sigla { get; set; }

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Display(Name = "E-mail:")]
        public string Email { get; set; }
        public int? AreaPaiID { get; set; }
        public int MunicipioID { get; set; }

        [Display(Name = "Permite tarefa externa?")]
        public bool PermiteTarefaExterna { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoArea SituacaoValorID { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Usuário:")]
        public int UsuarioCadastroID { get; set; }

        [Display(Name = "Usuário:")]
        public int? UsuarioAtualizacaoID { get; set; }

        [Display(Name = "Área Principal:")]
        public string AreaPai { get; set; }

        [Display(Name = "Município:")]
        public string Municipio { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }
        public IList<VisualizarAreaCargoViewModel> Cargos { get; set; } = new List<VisualizarAreaCargoViewModel>();
    }
}
