namespace Application.ViewModel.Reuniao.Votacao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using Visualizar;
    public class GerenciarVotacaoViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }
        public int ReuniaoVotacaoID { get; set; }
        public int ReuniaoID { get; set; }
        public int? QtdParticipantes { get; set; }
        public int? QtdQuorum { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        [Display(Name = "Data Início:")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Favorável:")]
        public int? QtdFavoravel { get; set; }

        [Display(Name = "Contrário:")]
        public int? QtdContrario { get; set; }

        [Display(Name = "Abstenções:")]
        public int? QtdAbstencao { get; set; }

        [Display(Name = "Não Participou:")]
        public int? QtdNaoParticipou { get; set; }

        [Display(Name = "Tipo:")]
        public ETipoVotacaoReuniao TipoVotacaoValorID { get; set; }

        [Display(Name = "Resultado:")]
        public EResultadoVotacao? ResultadoVotacaoValorID { get; set; }

        [Display(Name = "Resultado Final:")]
        public EResultadoVotacao? ResultadoFinalVotacaoValorID { get; set; }

        [Display(Name = "Opção Mais Votada:")]
        public string DescricaoOpcaoMaisVotada { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoReuniaoVotacao SituacaoValorID { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }

        public bool PodeIniciarVotacao { get; protected set; }
        public bool PodeVotar { get; protected set; }
        public bool PodePresidenteVotar { get; protected set; }
        public bool PodeColocarItensEmVotacao { get; protected set; }
        public bool PossuiItemAguardandoVotacaoOuEmVotacao { get; protected set; }

        //public IList<VisualizarReuniaoVotacaoItemViewModel> ItensVotacao { get; set; } = new List<VisualizarReuniaoVotacaoItemViewModel>();
        public IList<VisualizarReuniaoVotacaoParticipanteViewModel> ParticipantesVotacao { get; set; } = new List<VisualizarReuniaoVotacaoParticipanteViewModel>();
        public IList<VisualizarReuniaoVotacaoOpcaoViewModel> Opcoes { get; set; } = new List<VisualizarReuniaoVotacaoOpcaoViewModel>();


        public bool TipoVotacaoEhSecreata => new[] { ETipoVotacaoReuniao.Secreta, ETipoVotacaoReuniao.Por_Opção________Secreta }.Contains(TipoVotacaoValorID);

        public bool TipoVotacaoEhPorOpcao => new[] { ETipoVotacaoReuniao.Por_Opção, ETipoVotacaoReuniao.Por_Opção________Secreta }.Contains(TipoVotacaoValorID);
    }
}