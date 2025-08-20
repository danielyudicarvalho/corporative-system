namespace Application.ViewModel.Diaria.Solicitacao.DisponibilidadeOrcam.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes.Diaria;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaDisponibilidadeOrcamDiariaViewModel : BaseViewModel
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

        public List<ResultadoConsultaDisponibilidadeOrcamDiariaViewModel> Solicitacoes { get; set; } = new List<ResultadoConsultaDisponibilidadeOrcamDiariaViewModel>();
    }
}