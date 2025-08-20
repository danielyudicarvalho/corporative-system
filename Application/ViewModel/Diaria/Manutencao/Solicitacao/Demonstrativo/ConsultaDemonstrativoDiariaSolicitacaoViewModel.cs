namespace Application.ViewModel.Diaria.Manutencao.Solicitacao.Demonstrativo
{
    using Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaDemonstrativoDiariaSolicitacaoViewModel : BaseViewModel
    {
        [Display(Name = "CPF do Beneficiário:")]
        public string CPFBeneficiario { get; set; }

        [Display(Name = "Nome do Beneficiário:")]
        public string NomeBeneficiario { get; set; }

        [Display(Name = "Ano Referência:")]
        public int? AnoReferencia { get; set; }

        public List<ResultadoConsultaDemonstrativoDiariaSolicitacaoViewModel> Beneficiarios { get; set; } = new List<ResultadoConsultaDemonstrativoDiariaSolicitacaoViewModel>();
    }
}