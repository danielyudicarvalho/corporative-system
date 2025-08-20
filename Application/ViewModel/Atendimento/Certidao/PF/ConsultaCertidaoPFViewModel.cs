namespace Application.ViewModel.Atendimento.Certidao.PF
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaCertidaoPFViewModel : BaseViewModel
    {
        public ConsultaCertidaoPFViewModel()
        {
            Certidoes = new List<ResultadoConsultaCertidaoPessoaFisicaViewModel>();
        }

        public int? ProfissionalPessoaID { get; set; }

        [Display(Name = "Nº da certidão:")]
        public int? CertidaoPessoaFisicaID { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "CPF:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Data início:")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Tipo da Certidão:")]
        public ETipoCertidaoPF? TipoCertidaoPFValorID { get; set; }

        [Display(Name = "Nº do Processo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoPesquisaCertidaoPessoaFisica? SituacaoValorID { get; set; }

        [Display(Name = "Número da ART:"), StringLength(13, ErrorMessage = "Máximo 13 caracteres!")]
        public string NumeroArt { get; set; }

        public IEnumerable<ResultadoConsultaCertidaoPessoaFisicaViewModel> Certidoes { get; set; }
    }
}