namespace Application.ViewModel.Reuniao.Votacao
{
    using Base;
    using Domain.Logic.ConstantTypes.Reuniao;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Visualizar;
    public class VotarReuniaoViewModel : BaseViewModel
    {
        public int ReuniaoVotacaoID { get; set; }
        public Guid Codigo { get; set; }
        public Guid CodigoParticipante { get; set; }
        public string DescricaoOpcaoVotada { get; set; }

        [Display(Name = "Tipo Votação:")]
        public ETipoVotacaoReuniao TipoVotacaoValorID { get; set; }

        public bool EhVotacaoPorOpcao { get;  protected set; }

        [Display(Name = "Voto:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoOpcaoVotoReuniao? VotoValorID { get; set; }

        [Display(Name = "Senha:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(80, ErrorMessage = "A {0} deve possuir no mínimo {2} caracteres.", MinimumLength = 6)]
        public string Senha { get; set; }


        [Display(Name = "Voto:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ReuniaoVotacaoOpcaoID { get; set; }
        public IList<VisualizarReuniaoVotacaoOpcaoViewModel> OpcoesDeVoto { get; set; } = new List<VisualizarReuniaoVotacaoOpcaoViewModel>();

        //public List<VisualizarReuniaoItemViewModel> Itens { get; set; } = new List<VisualizarReuniaoItemViewModel>();
    }
}