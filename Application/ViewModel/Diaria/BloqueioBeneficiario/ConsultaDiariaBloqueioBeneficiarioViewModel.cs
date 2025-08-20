namespace Application.ViewModel.Diaria.BloqueioBeneficiario
{
    using Base;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaDiariaBloqueioBeneficiarioViewModel : BaseViewModel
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

        [Display(Name = "Prazo Transcorrido:")]
        public int? PrazoTranscorridoDevolucaoValor { get; set; }

        //[Display(Name = "Prazo Transcorrido Prestação Contas:")]
        //public int? PrazoTranscorridoPrestacao { get; set; }

        public List<ResultadoConsultaDiariaBloqueioBeneficiarioViewModel> Solicitacoes { get; set; } = new List<ResultadoConsultaDiariaBloqueioBeneficiarioViewModel>();
        public List<Guid> SolicitacoesBloqueio { get; set; } = new List<Guid>();
    }
}