namespace Application.ViewModel.Diaria.Solicitacao.Visualizar
{
    using AlcadaAprovacao.Visualizar;
    using Base;
    using Cadastro.Arquivo.Anexo;
    using Cotacao;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarDiariaSolicitacaoViewModel : BaseViewModel
    {
        public Guid Id { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public int? DiariaSolicitacaoPaiID { get; set; }
        public int? DiariaSolicitacaoSubstitutaID { get; set; }
        public Guid? DiariaSolicitacaoPaiGuid { get; set; }
        public Guid? DiariaSolicitacaoSubstitutaGuid { get; set; }
        public int? ProcessoAdministrativoID { get; set; }
        public long? ProtocoloID { get; set; }
        public int PessoaFisicaID { get; set; }
        public int? DiariaCotacaoValidaID { get; set; }
        public bool PodeAnalisarPrestacaoConta { get; protected set; }
        public bool PodePrestarContas { get; protected set; }
        public bool PodeAlterarSituacao { get; protected set; }
        public bool PodeSolicitarDevolucaoValores { get; protected set; }
        public bool PodeCancelarDevolucaoValores { get; protected set; }
        public bool PodeRealizarDevolucaoValores { get; protected set; }
        public bool PodeDesbloquearBeneficiarioPorDevolucaoValor { get; protected set; }
        public bool PodeSolicitarReembolso { get; protected set; }
        public bool PodeInformarPagamento { get; protected set; }
        public bool PodeCancelarSolicitacao { get; protected set; }
        public EAbaPainelVisualizacaoDiaria? AbaAtivaPainelVisualizacao { get; set; }
        public string UrlRetorno { get; set; }

        [Display(Name = "Beneficiário:")]
        public string PessoaFisica { get; set; }
        public string Nome { get; set; }

        [Display(Name = "Tipo Beneficiário:")]
        public ETipoBeneficiario TipoBeneficiarioValorID { get; set; }

        [Display(Name = "Tipo da Participação:")]
        public ETipoParticipacao TipoParticipacaoValorID { get; set; }

        [Display(Name = "Data de Início:")]
        public DateTime? DataInicioEvento { get; set; }

        [Display(Name = "Data de Término:")]
        public DateTime? DataFimEvento { get; set; }

        [Display(Name = "Custos ou Taxa de Inscrição Pagos pelo CREA?")]
        public bool ValorEventoPagoCrea { get; set; }

        [Display(Name = "Custo, Taxa de Inscrição:")]
        public decimal? ValorEvento { get; set; }

        public int? AgendaReuniaoID { get; set; }

        [Display(Name = "Agenda:")]
        public string AgendaReuniao { get; set; }

        [Display(Name = "Objetivo da Viagem:")]
        public string Objetivo { get; set; }

        [Display(Name = "Justificativa:")]
        public string Justificativa { get; set; }

        public int? DiariaAlcadaAprovacaoID { get; set; }
        [Display(Name = "Alçada de Aprovação:")]
        public string AreaAlcadaAprovacao { get; set; }

        public int? OrdemAprovadorAtual { get; set; }
        public int? DiariaAutorizadorID { get; set; }

        [Display(Name = "Autorizador:")]
        public string Autorizador { get; set; }


        [Display(Name = "Autorizador:")]
        public string UsuarioAutorizador { get; set; }

        [Display(Name = "Data Autorização:")]
        public DateTime? DataAutorizacao { get; set; }

        [Display(Name = "Motivo Bloqueio:")]
        public string MotivoBloqueio { get; set; }

        [Display(Name = "Justificativa Autorização:")]
        public string JustificativaAutorizacao { get; set; }


        public int? DiariaMotivoRejeicaoID { get; set; }

        [Display(Name = "Motivo da Rejeição:")]
        public string MotivoRejeicao { get; set; }

        [Display(Name = "Justificativa para Correção:")]
        public string JustificativaRejeicaoCorrecao { get; set; }

        [Display(Name = "Última Ação:")]
        public EAcaoDiariaSolicitacao UltimaAcaoValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDiariaSolicitacao SituacaoValorID { get; set; }

        [Display(Name = "Motivo:")]
        public string Motivo { get; set; }

        [Display(Name = "Data de Conclusão:")]
        public DateTime? DataConclusao { get; set; }

        [Display(Name = "Data de Pagamento:")]
        public DateTime? DataPagamento { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Protocolo:")]
        public string ProtocoloFormatado { get; set; }

        public int UsuarioCadastroID { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        public int? UsuarioAtualizacaoID { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }
        public bool PodeSerAlterada { get; protected set; }
        public bool SituacaoPermiteCopia { get; protected set; }
        public bool DeveAnalisarDevolucaoDeValores { get; protected set; }

        [Display(Name = "Dados Bancários:")]
        public string ContaBancaria { get; set; }

        [Display(Name = "Chave Pix:")]
        public string ChavePix { get; set; }

        [Display(Name = "Memória de cálculo:")]
        public string MemoriaCalculoEventoExterno { get; set; }

        [Display(Name = "Valor total de diárias:")]
        public decimal? ValorTotalDiariaEventoExterno { get; set; }

        [Display(Name = "Total a Pagar:")]
        public decimal ValorTotalPagar { get; set; }

        public VisualizarDiariaAlcadaAprovacaoViewModel AlcadaAprovacao { get; set; }

        public IList<VisualizarDiariaSolicitacaoHistoricoViewModel> Historicos { get; set; } = new List<VisualizarDiariaSolicitacaoHistoricoViewModel>();
        public IList<VisualizarDiariaSolicitacaoRoteiroViewModel> RoteirosAtivos { get; set; } = new List<VisualizarDiariaSolicitacaoRoteiroViewModel>();
        public IList<VisualizarDiariaSolicitacaoAprovacaoViewModel> Aprovacoes { get; set; } = new List<VisualizarDiariaSolicitacaoAprovacaoViewModel>();
        public IList<VisualizarDiariaPrestacaoContaViewModel> PrestacoesDeConta { get; set; } = new List<VisualizarDiariaPrestacaoContaViewModel>();
        public IList<VisualizarDiariaDevolucaoValorViewModel> DevolucaoDeValores { get; set; } = new List<VisualizarDiariaDevolucaoValorViewModel>();
        public IList<VisualizarDiariaSolicitacaoBloqueioViewModel> Bloqueios { get; set; } = new List<VisualizarDiariaSolicitacaoBloqueioViewModel>();
        public IList<VisualizarDiariaSolicitacaoAnexoViewModel> AnexosAtivos { get; set; } = new List<VisualizarDiariaSolicitacaoAnexoViewModel>();
        public IList<VisualizarDiariaCotacaoViewModel> Cotacoes { get; set; } = new List<VisualizarDiariaCotacaoViewModel>();
        public IList<VisualizarDiariaReembolsoViewModel> Reembolsos { get; set; } = new List<VisualizarDiariaReembolsoViewModel>();

        public VisualizarAnexoViewModel Anexo { get; set; }

        public string AbaPainelVisualizacaoEhAtiva(EAbaPainelVisualizacaoDiaria abaPainelVisualizacaoDiaria)
        {
            if (abaPainelVisualizacaoDiaria == AbaAtivaPainelVisualizacao || !AbaAtivaPainelVisualizacao.HasValue && abaPainelVisualizacaoDiaria == EAbaPainelVisualizacaoDiaria.Histórico) return "active";

            return string.Empty;
        }
    }

    public enum EAbaPainelVisualizacaoDiaria
    {
        Histórico,
        Roteiro,
        Complemento,
        Anexo,
        Alçada_de_Aprovação,
        Demonstrativo_de_Despesa,
        Cotação,
        Prestação_de_Contas,
        Reembolso,
        Devolução_De_Valor,
        Bloqueio
    }
}