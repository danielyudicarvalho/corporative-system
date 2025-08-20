namespace Application.ViewModel.Processo.AutoInfracao.Visualizar
{
    using Administrativo;
    using Administrativo.Documento;
    using Base;
    using Cadastro.Pessoa;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Fiscalizacao.FichaVisita;
    using Fiscalizacao.FichaVisita.Auto;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    public class VisualizarProcessoAutoInfracaoViewModel : BaseViewModel
    {
        public VisualizarProcessoAutoInfracaoViewModel()
        {
            ExibirNomeUsuarioAcao = true;
            UtilizarImpressaoBoletoConsultaPublica = false;
        }

        public EAbaVisualizarProcessoAutoInfracao? AbaAtual { get; set; }
        public bool AutuadoEhEmpresaOuProfissionalDoSistema { get; set; }
        public string CpfCnpjAutuado { get; set; }
        public string NomeAutuado { get; set; }
        public string EmailAutuado { get; set; }
        public int ProcessoAutoInfracaoID { get; set; }
        public int? UsuarioBloqueioDistribuicaoID { get; set; }
        public string AnalistaRelatorDiligenciaImpedimento { get; set; }
        public ETipoDiligenciaImpedimentoProcessoAutoInfracao? TipoDiligenciaImpedimentoValorID { get; set; }
        public bool PodeAtualizarSituacao { get; internal set; }
        public bool PodeImprimirOuGerarBoleto { get; internal set; }
        public bool PodeInformarJulgamento { get; internal set; }
        public bool PodeTransferirJulgamento { get; internal set; }
        public bool PodeDistribuir { get; internal set; }
        public bool PodeDistribuirAnalistaTecnico { get; internal set; }
        public bool PodeAlterarTipoProcesso { get; internal set; }
        public bool PodeAlterarModalidade { get; internal set; }
        public bool PodeInformarDecisaoInstancia { get; internal set; }
        public bool PodeInformarConfissaoDivida { get; internal set; }
        public bool PodeSolicitarAssinaturaConfissao { get; internal set; }
        public bool PodeApresentarRecurso { get; internal set; }
        public bool PossuiRecursoAtivoParaUltimoJulgamento { get; internal set; }
        public bool PodeEnviarParaJulgamento { get; internal set; }
        public bool PodeRelatar { get; internal set; }
        public bool PodeGerarOficio { get; internal set; }
        public bool PodeGerarTituloFinanceiro { get; internal set; }
        public bool PodeImprimirBoletoGerado { get; internal set; }
        public bool PodeGerarSegundaViaBoleto { get; internal set; }
        public bool PodeCancelarConfissaoDeDivida { get; internal set; }
        public bool PodeBloquearEmissaoDeCertidao { get; internal set; }
        public bool PodeDesbloquearEmissaoDeCertidao { get; internal set; }
        public bool PodeAlterarSituacaoRelato { get; internal set; }
        public bool PodeAlterarSituacaoPenalidadeJulgamento { get; internal set; }
        public bool PodeInstruir { get; internal set; }

        [Display(Name = "Bloquear Emissão de Certidao?:")]
        public bool BloquearEmissaoDeCertidao { get; set; }
        public bool UtilizarImpressaoBoletoConsultaPublica { get; set; }
        public bool ExibirNomeUsuarioAcao { get; set; }

        [Display(Name = "Processo Administrativo:")]
        public int ProcessoAdministrativoID { get; set; }

        [Display(Name = "Auto Infração:")]
        public int? AutoInfracaoID { get; set; }

        [Display(Name = "Endereço Autuado:")]
        public int EnderecoAutuadoID { get; set; }

        [Display(Name = "Data de Autuação:")]
        public DateTime DataAutuacao { get; set; }

        [Display(Name = "Data do Recebimento do Processo:")]
        public DateTime? DataRecebimentoProcesso { get; set; }

        [Display(Name = "Irregularidade Fiscalizada:")]
        public int IrregularidadeFiscalizadaID { get; set; }

        [Display(Name = "Fiscal Autuação:")]
        public int FiscalAutuacaoID { get; set; }

        [Display(Name = "Tipo do Processo:")]
        public ETipoProcessoAutoInfracao? TipoProcessoValorID { get; set; }

        [Display(Name = "Situação da Postagem:")]
        public ESituacaoPostagem SituacaoPostagemValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoProcessoAutoInfracao SituacaoValorID { get; set; }

        [Display(Name = "Justificativa:")]
        public string Justificativa { get; set; }

        [Display(Name = "Motivo:")]
        public int? ProcessoMotivoID { get; set; }

        [Display(Name = "Instância Julgadora:")]
        public int? ProcessoAIInstanciaJulgadoraID { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Modalidade:")]
        public EModalidadeCurso? ModalidadeValorID { get; set; }

        [Display(Name = "Motivo Modalidade:")]
        public int? ProcessoMotivoModalidadeID { get; set; }

        [Display(Name = "Justificativa Modalidade:")]
        public string JustificativaModalidade { get; set; }

        public ProcessoAdministrativoViewModel ProcessoAdministrativo { get; set; }
        public AutoInfracaoViewModel AutoInfracao { get; set; }
        public EnderecoFiscalizacaoViewModel Endereco { get; set; }
        public IrregularidadeFiscalizadaViewModel IrregularidadeFiscalizada { get; set; }
        public PessoaFisicaViewModel Fiscal { get; set; }
        public ProcessoMotivoViewModel ProcessoMotivo { get; set; }
        public VisualizarProcessoAIJulgamentoViewModel ProcessoAIJulgamentoValido { get; set; }
        public ProcessoAIInstanciaJulgadoraViewModel ProcessoAIInstanciaJulgadora { get; set; }

        public List<ProcessoAdmDocumentoViewModel> Documentos { get; set; } = new List<ProcessoAdmDocumentoViewModel>();
        public List<VisualizarProcessoAIJulgamentoViewModel> Julgamentos { get; set; } = new List<VisualizarProcessoAIJulgamentoViewModel>();
        public List<VisualizarProcessoAIHistoricoViewModel> Historicos { get; set; } = new List<VisualizarProcessoAIHistoricoViewModel>();
        public List<VisualizarProcessoAIConfissaoDividaViewModel> ConfissoesDeDivida { get; set; } = new List<VisualizarProcessoAIConfissaoDividaViewModel>();
        public List<VisualizarProcessoAutoInfracaoAutuadoViewModel> ProcessosAutuado { get; set; } = new List<VisualizarProcessoAutoInfracaoAutuadoViewModel>();
        public List<VisualizarProcessoAIRecursoViewModel> Recursos { get; set; } = new List<VisualizarProcessoAIRecursoViewModel>();

        public List<VisualizarProcessoAIJulgamentoViewModel> JulgamentosAtivos => Julgamentos.Where(x => x.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO).OrderBy(j => j.DataCadastro).ToList();
        public List<VisualizarProcessoAIConfissaoDividaViewModel> ConfissoesDeDividaAtivas => ConfissoesDeDivida.Where(x => x.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO).ToList();

        public bool PodeRelatarPorUsuarioLogado => UsuarioEstaLogado
            && PodeRelatar
            && ProcessoAdministrativo.UsuarioAtribuicaoID == UsuarioLogado.UsuarioID
            && JulgamentosAtivos.Last().RelatorPessoaID == UsuarioLogado.PessoaID;

        public bool PodeDistribuirPorUsuarioLogado => UsuarioEstaLogado
            && PodeDistribuir
            && (!UsuarioBloqueioDistribuicaoID.HasValue || UsuarioBloqueioDistribuicaoID == UsuarioLogado.UsuarioID);

        public int? ObterUltimoProcessoAIJulgamentoID()
        {
            return JulgamentosAtivos.LastOrDefault()?.ProcessoAIJulgamentoID;
        }

        public bool JulgamentoValidoPossuiInstrucaoTecnica()
        {
            return ProcessoAIJulgamentoValido != null && ProcessoAIJulgamentoValido.PossuiInstrucaoTecnica;
        }

        public string AbaAtiva(EAbaVisualizarProcessoAutoInfracao aba)
        {
            return !AbaAtual.HasValue && aba == EAbaVisualizarProcessoAutoInfracao.Histórico || aba == AbaAtual ? "active" : string.Empty;
        }
    }

    public enum EAbaVisualizarProcessoAutoInfracao
    {
        Histórico = 1,
        Julgamento = 2,
        Recurso = 3,
        Controle_de_Assinatura = 4,
        Processo_Reincidente = 5,
        Pagamento = 6
    }
}