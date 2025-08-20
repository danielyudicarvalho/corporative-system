namespace Application.ViewModel.Reuniao.Votacao.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    public class VisualizarReuniaoVotacaoViewModel
    {
        public int ReuniaoVotacaoID { get; set; }
        public int ReuniaoID { get; set; }
        public int? QtdParticipantes { get; set; }
        public int? QtdQuorum { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public ESituacaoReuniaoVotacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public bool EhVotacaoPorOpcao { get; protected set; }

        [Display(Name = "Tipo da Votação:")]
        public ETipoVotacaoReuniao TipoVotacaoValorID { get; set; }

        [Display(Name = "Favorável:")]
        public int? QtdFavoravel { get; set; }

        [Display(Name = "Contrário:")]
        public int? QtdContrario { get; set; }

        [Display(Name = "Abstenções:")]
        public int? QtdAbstencao { get; set; }

        [Display(Name = "Não participou:")]
        public int? QtdNaoParticipou { get; set; }

        [Display(Name = "Resultado:")]
        public EResultadoVotacao? ResultadoVotacaoValorID { get; set; }

        [Display(Name = "Resultado Final:")]
        public EResultadoVotacao? ResultadoFinalVotacaoValorID { get; set; }

        [Display(Name = "O~pção Mais Votada:")]
        public VisualizarReuniaoVotacaoOpcaoViewModel OpcaoMaisVotada { get; set; }

        public List<VisualizarReuniaoVotacaoOpcaoViewModel> OpcoesAtivas { get; set; } = new List<VisualizarReuniaoVotacaoOpcaoViewModel>();
    }
}