namespace Application.ViewModel.Diaria.Manutencao.Cotacao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaDiariaGestaoCotacaoPassagensViewModel : BaseViewModel
    {
        [Display(Name = "Número Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "CPF do Beneficiário:")]
        public string CPFBeneficiario { get; set; }

        [Display(Name = "Nome do Beneficiário:")]
        public string NomeBeneficiario { get; set; }

        [Display(Name = "Situação da Cotação:")]
        public ESituacaoDiariaCotacao? SituacaoValorID { get; set; }

        [Display(Name = "Situação da Solicitação:")]
        public ESituacaoDiariaSolicitacao? SituacaoSolicitacaoValorID { get; set; }

        public List<ResultadoConsultaDiariaSolicitacaoViewModel> Solicitacoes { get; set; } = new List<ResultadoConsultaDiariaSolicitacaoViewModel>();
    }
}