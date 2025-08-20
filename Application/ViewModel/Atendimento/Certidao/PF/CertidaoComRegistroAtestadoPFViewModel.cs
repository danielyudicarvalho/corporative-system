namespace Application.ViewModel.Atendimento.Certidao.PF
{
    using Solicitacao.PF;
    using System.ComponentModel.DataAnnotations;

    public class CertidaoComRegistroAtestadoPFViewModel : SolicitanteViewModel
    {
        [Display(Name = "Último Intervalo de Selo:")]
        public int UltimoIntervaloDeSelo { get; set; }

        [Display(Name = "Nº da Certidão:")]
        public int CertidaoPessoaFisicaID { get; set; }

        [Display(Name = "Nº do Processo:")]
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Selo Inicial:"), Required(ErrorMessage = "Informe o Selo Inicial!")]
        public int? SeloInicial { get; set; }

        [Display(Name = "Selo Final:"), Required(ErrorMessage = "Informe o Selo Final!")]
        public int? SeloFinal { get; set; }
    }
}