namespace Application.ViewModel.Diaria.Manutencao.Solicitacao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class ConsultaDiariaSolicitacaoViewModel : BaseViewModel
    {
        [Display(Name = "Número Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "CPF do Beneficiário:")]
        public string CPFBeneficiario { get; set; }

        [Display(Name = "Nome do Beneficiário:")]
        public string NomeBeneficiario { get; set; }

        [Display(Name = "Tipo Beneficiário:")]
        public ETipoBeneficiario? TipoBeneficiarioValorID { get; set; }

        [Display(Name = "Tipo Participação:")]
        public ETipoParticipacao? TipoParticipacaoValorID { get; set; }

        [Display(Name = "Reunião:")]
        public int? AgendaReuniaoID { get; set; }
        public List<SelectListItem> Reunioes { get; set; } = new List<SelectListItem>();

        [Display(Name = "Situação:")]
        public ESituacaoDiariaSolicitacao? SituacaoValorID { get; set; }

        [Display(Name = "Data Conclusão:")]
        public DateTime? DataConclusaoInicial { get; set; }

        [Display(Name = "Data Conclusão:")]
        public DateTime? DataConclusaoFinal { get; set; }

        [Display(Name = "Existem documentos ainda não assinados?")]
        public bool PossuiDocumentoPendenteDeAssinatura { get; set; }

        [Display(Name = "Todos os documentos já foram assinados?")]
        public bool TodosDocumentosForamAssinados { get; set; }

        [Display(Name = "Possui bloqueio ativo?")]
        public bool PossuiBloqueioAtivo { get; set; }

        [Display(Name = "Motivo do bloqueio:")]
        public EMotivoBloqueioSolicitacaoDiaria? MotivoBloqueioValorID { get; set; }

        public List<ResultadoConsultaDiariaSolicitacaoViewModel> Solicitacoes { get; set; } = new List<ResultadoConsultaDiariaSolicitacaoViewModel>();
    }
}