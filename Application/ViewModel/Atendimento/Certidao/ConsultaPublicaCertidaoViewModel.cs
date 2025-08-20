namespace Application.ViewModel.Atendimento.Certidao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using PF;
    using PJ;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaPublicaCertidaoViewModel : BaseViewModel
    {
        [Required(ErrorMessage = "Informe o número da figura acima!"), Display(Name = "Verificação de segurança:")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Código de controle da certidão:"), Required(ErrorMessage = "Informe o Código de controle da certidão!"), StringLength(36, ErrorMessage = "Máximo 36 caracteres!")]
        public string CodigoControleCertidao { get; set; }

        [Display(Name = "Tipo da Certidão:"), Required(ErrorMessage = "Informe o Tipo da Certidão!")]
        public ETipoCertidao? TipoCertidao { get; set; }

        public CertidaoPessoaFisicaViewModel CertidaoPessoaFisica { get; set; }
        public ResultadoConsultaPublicaCertidaoPJViewModel CertidaoPessoaJuridica { get; set; }

        public bool PodeImprimirPdfPF()
        {
            return CertidaoPessoaFisica != null && CertidaoPessoaFisica.EstaValida && CertidaoPessoaFisica.SituacaoValorID == ESituacaoCertidaoPessoaFisica.ATIVA;
        }

        public bool PodeImprimirPdfPJ()
        {
            return CertidaoPessoaJuridica != null && CertidaoPessoaJuridica.EstaValida && CertidaoPessoaJuridica.SituacaoValorID == ESituacaoCertidaoPessoaJuridica.ATIVA;
        }

    }



}