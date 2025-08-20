using System.Linq;

namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using ViewModel.Cadastro.ProfissionalSistema.Visualizar;
    public class VisualizarDividaAtivaViewModel : BaseViewModel
    {
        public int DividaAtivaID { get; set; }
        public int? AnuidadeCobrancaID { get; set; }
        public int? ProcessoAutoInfracaoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public int? DividaAtivaCobrancaValidaID { get; set; }
        public int? UltimaDividaAtivaAtualizacaoPassoID { get; set; }
        public bool PodeAtualizarSituacao { get; internal set; }
        public bool PodeGerarCartaCobranca { get; internal set; }
        public bool PodeCancelarCartaCobranca { get; internal set; }
        public bool PodeInformarAnexoCartaCobranca { get; internal set; }
        public bool PodeGerarNotificacaoInscricao { get; internal set; }
        public bool PodeCancelarNotificacaoInscricao { get; internal set; }
        public bool PodeInformarAnexoNotificacaoInscricao { get; internal set; }
        public bool PodeGerarTermoInscricao { get; internal set; }
        public bool PodeCancelarTermoInscricao { get; internal set; }
        public bool PodeCancelarProtesto { get; internal set; }
        public bool PodeInformarAnexoTermoInscricao { get; internal set; }
        public bool PodeGerarCDA { get; internal set; }
        public bool PodeInformarAnexoCDA { get; internal set; }
        public bool PodeCancelarCDA { get; internal set; }
        public bool PodeEnviarProcessoParaProtesto { get; internal set; }
        public bool PodeInformarDataPagamentoCartorio { get; internal set; }
        public bool PodeEnviarProcessoParaCADIN { get; internal set; }
        public bool PodeGerarBoletoCobrancaAdm { get; internal set; }
        public bool PodeGerar2ViaBoletoCobrancaAdm { get; internal set; }
        public bool PodeCancelarPagamento { get; internal set; }
        public bool PodeInformarDataProtesto { get; internal set; }
        public bool PodeAtualizarInformacoesCADIN { get; internal set; }
        public int? DividaAtivaCobrancaExecucaoFiscalID { get; internal set; }
        public bool PodeAlterarDataTermoInicial { get; internal set; }
        public bool PodeDarAndamentoNaReanaliseRealizada { get; internal set; }
        public EAbaPainelVisualizacaoDividaAtiva? AbaAtivaPainelVisualizacao { get; set; }

        public int? PessoaID { get; set; }
        public bool EhEmpresaOuProfissionalDoSistemaConfeaCrea { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpjInteressado { get; set; }

        [Display(Name = "Nome:")]
        public string NomeInteressado { get; set; }

        [Display(Name = "Número Processo:")]
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Tipo do Processo:")]
        public ETipoProcessoDividaAtiva TipoProcessoValorID { get; set; }

        [Display(Name = "Data do Cadastro/Recebimento:")]
        public DateTime DataRecebimento { get; set; }

        [Display(Name = "Fase:")]
        public EFaseDividaAtiva FaseValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDividaAtiva SituacaoValorID { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }

        public VisualizarDividaAtivaAIViewModel DividaAtivaAI { get; set; }
        public VisualizarDividaAtivaCobrancaViewModel DividaAtivaCobrancaValida { get; set; }
        public VisualizarDividaAtivaTCRescindidoViewModel TermoConfissaoRescindido { get; set; }
        public VisualizarDividaAtivaAtualizacaoPassoViewModel UltimoPasso { get; set; }

        public List<VisualizarDividaAtivaHistoricoViewModel> Historicos { get; set; } = new List<VisualizarDividaAtivaHistoricoViewModel>();
        public List<VisualizarDividaAtivaAnuidadeViewModel> Anuidades { get; set; } = new List<VisualizarDividaAtivaAnuidadeViewModel>();
        public List<VisualizarDividaAtivaAtualizacaoPassoViewModel> Passos { get; set; } = new List<VisualizarDividaAtivaAtualizacaoPassoViewModel>();
        public List<VisualizarDividaAtivaCobrancaViewModel> Cobrancas { get; set; } = new List<VisualizarDividaAtivaCobrancaViewModel>();
        public List<VisualizarDividaAtivaAnuidadeViewModel> AnuidadesAtivas { get; set; } = new List<VisualizarDividaAtivaAnuidadeViewModel>();
        public List<VisualizarDividaAtivaCobrancaViewModel> CobrancasAtivas { get; set; } = new List<VisualizarDividaAtivaCobrancaViewModel>();
        public List<VisualizarDividaAtivaCobrancaViewModel> CobrancasCanceladas { get; set; } = new List<VisualizarDividaAtivaCobrancaViewModel>();
        public List<VisualizarProfissionalTituloViewModel> TitulosProfissional { get; set; } = new List<VisualizarProfissionalTituloViewModel>();


        public bool PodeObterValorParaPagamento()
        {
            return FaseValorID == EFaseDividaAtiva.Administrativa &&
                   SituacaoValorID != ESituacaoDividaAtiva.PRÉ_CADASTRO &&
                   !new[]
                   {
                       ESituacaoPagamentoDividaAtivaCobranca.PAGO,
                       ESituacaoPagamentoDividaAtivaCobranca.PAGO_EM_CARTÓRIO,
                       ESituacaoPagamentoDividaAtivaCobranca.PAGO_EM_JUÍZO
                   }.Contains(DividaAtivaCobrancaValida?.SituacaoPagamentoValorID ?? 0);

        }

        public string AbaPainelVisualizacaoEhAtiva(EAbaPainelVisualizacaoDividaAtiva aba)
        {
            if (aba == AbaAtivaPainelVisualizacao || !AbaAtivaPainelVisualizacao.HasValue && aba == EAbaPainelVisualizacaoDividaAtiva.Histórico) return "active";

            return string.Empty;
        }
    }

    public enum EAbaPainelVisualizacaoDividaAtiva
    {
        Histórico,
        Processo,
        Carta_de_Cobrança,
        Certidão_de_Dívida_Ativa,
        CADIN,
        Protesto,
        Pagamento,
        Notificação_de_Inscrição,
        Termo_de_Inscrição,
    }
}