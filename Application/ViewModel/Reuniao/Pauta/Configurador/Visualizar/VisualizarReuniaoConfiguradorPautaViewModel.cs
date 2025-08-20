namespace Application.ViewModel.Reuniao.Pauta.Configurador.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarReuniaoConfiguradorPautaViewModel : BaseViewModel
    {
        public int ReuniaoConfiguradorPautaID { get; set; }
        public int? ReuniaoConfiguradorPautaPaiID { get; set; }
        public EFinalidadeReuniao FinalidadeValorID { get; set; }
        public bool PodeSerCancelado { get; protected set; }

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Display(Name = "Sequência:")]
        public int Sequencia { get; set; }

        [Display(Name = "Deve Haver Votação")]
        public bool DeveHaverVotacao { get; set; }

        [Display(Name = "Tipo da Votação:")]
        public ETipoVotacaoReuniao? TipoVotacaoValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoReuniaoConfiguradorPauta SituacaoValorID { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }

        public List<VisualizarReuniaoConfiguradorPautaViewModel> ItensFilhos { get; set; } = new List<VisualizarReuniaoConfiguradorPautaViewModel>();
    }
}