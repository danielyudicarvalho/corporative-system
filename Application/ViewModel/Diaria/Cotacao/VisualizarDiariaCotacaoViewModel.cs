namespace Application.ViewModel.Diaria.Cotacao
{
    using Base;
    using Cadastro.Arquivo.Anexo;
    using Domain.Logic.ConstantTypes;
    using Solicitacao.Visualizar;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarDiariaCotacaoViewModel : BaseViewModel
    {
        public int DiariaCotacaoID { get; set; }
        public Guid Id { get; set; }

        [Display(Name = "Beneficiário:")]
        public string PessoaFisica { get; set; }

        public string NumeroProtocoloFormatado { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public int? DiariaCotacaoAnteriorID { get; set; }
        public string UrlRetorno { get; set; }
        public bool PodeEscolherPassagem { get; protected set; }
        public bool PodeAnalisarPassagem { get; protected set; }
        public bool PodeAutorizarEmissaoPassagem { get; protected set; }
        public bool PodeAlterarSituacao { get; protected set; }

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Display(Name = "Opção:")]
        public string Opcao { get; set; }

        [Display(Name = "Motivo:")]
        public string Motivo { get; set; }

        [Display(Name = "Justificativa:")]
        public string Justificativa { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDiariaCotacao SituacaoValorID { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }

        public List<VisualizarDiariaCotacaoPassagemViewModel> Passagens { get; set; } = new List<VisualizarDiariaCotacaoPassagemViewModel>();
        public List<VisualizarDiariaCotacaoHistoricoViewModel> Historicos { get; set; } = new List<VisualizarDiariaCotacaoHistoricoViewModel>();
        public List<VisualizarDiariaSolicitacaoRoteiroViewModel> Roteiros { get; set; } = new List<VisualizarDiariaSolicitacaoRoteiroViewModel>();

        public VisualizarAnexoViewModel Anexo { get; set; }
    }
}