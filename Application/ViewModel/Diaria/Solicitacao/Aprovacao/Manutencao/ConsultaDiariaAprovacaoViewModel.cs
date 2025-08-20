namespace Application.ViewModel.Diaria.Solicitacao.Aprovacao.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes.Diaria;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaDiariaAprovacaoViewModel : BaseViewModel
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

        public List<ResultadoConsultaDiariaAprovacaoViewModel> Solicitacoes { get; set; } = new List<ResultadoConsultaDiariaAprovacaoViewModel>();
        public List<string> SolicitacoesAprovacao { get; set; } = new List<string>();
    }
}