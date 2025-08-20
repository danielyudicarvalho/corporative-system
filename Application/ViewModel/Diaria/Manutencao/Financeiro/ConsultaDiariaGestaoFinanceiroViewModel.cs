namespace Application.ViewModel.Diaria.Manutencao.Financeiro
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaDiariaGestaoFinanceiroViewModel : BaseViewModel
    {
        [Display(Name = "Número Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "CPF do Beneficiário:")]
        public string CPFBeneficiario { get; set; }

        [Display(Name = "Nome do Beneficiário:")]
        public string NomeBeneficiario { get; set; }

        [Display(Name = "Tipo Participação:")]
        public ETipoParticipacao? TipoParticipacaoValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDiariaSolicitacaoFinanceiro? SituacaoValorID { get; set; }

        [Display(Name = "Devolução Valor/Assinatura Documento:")]
        public ESituacaoDevolucaoValorAssinaturaDocDiaria? SituacaoDevolucaoValorDocumentoDiariaValorID { get; set; }

        [Display(Name = "Motivo do bloqueio:")]
        public EMotivoBloqueioSolicitacaoDiaria? MotivoBloqueioValorID { get; set; }

        public List<ResultadoConsultaDiariaSolicitacaoViewModel> Solicitacoes { get; set; } = new List<ResultadoConsultaDiariaSolicitacaoViewModel>();
    }

    public enum ESituacaoDiariaSolicitacaoFinanceiro
    {
        AGUARDANDO_EMPENHO = ESituacaoDiariaSolicitacao.AGUARDANDO_EMPENHO,
        AGUARDANDO_DISPONIBILIDADE_ORÇAMENTÁRIA = ESituacaoDiariaSolicitacao.AGUARDANDO_DISPONIBILIDADE_ORÇAMENTÁRIA,
        AGUARDANDO_AUTORIZAÇÃO_PARA_PAGAMENTO = ESituacaoDiariaSolicitacao.AGUARDANDO_AUTORIZAÇÃO_PARA_PAGAMENTO,
        AUTORIZADA = ESituacaoDiariaSolicitacao.AUTORIZADA,
        AGUARDANDO_DOCUMENTAÇÃO = ESituacaoDiariaSolicitacao.AGUARDANDO_DOCUMENTAÇÃO,
        DOCUMENTAÇÃO_RECEBIDA = ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA,
        AGUARDANDO_ASSINATURA = ESituacaoDiariaSolicitacao.AGUARDANDO_ASSINATURA,
        AGUARDANDO_PRESTAÇÃO_DE_CONTAS = ESituacaoDiariaSolicitacao.AGUARDANDO_PRESTAÇÃO_DE_CONTAS,
        AGUARDANDO_ANÁLISE_DA_PRESTAÇÃO_DE_CONTAS = ESituacaoDiariaSolicitacao.AGUARDANDO_ANÁLISE_DA_PRESTAÇÃO_DE_CONTAS,
        PRESTAÇÃO_DE_CONTAS_REJEITADA_COM_DEVOLUÇÃO_DE_VALORES = ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA_COM_DEVOLUÇÃO_DE_VALORES,
        PRESTAÇÃO_DE_CONTAS_REJEITADA = ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA,
        DEVOLUÇÃO_DE_VALORES = ESituacaoDiariaSolicitacao.DEVOLUÇÃO_DE_VALORES,
        
    }

    public enum ESituacaoDevolucaoValorAssinaturaDocDiaria
    {
        Aguardando_análise_de_devolução_de_valores,
        Existem_documentos_ainda_não_assinados,
        Todos_os_documentos_já_foram_assinados
    }
}