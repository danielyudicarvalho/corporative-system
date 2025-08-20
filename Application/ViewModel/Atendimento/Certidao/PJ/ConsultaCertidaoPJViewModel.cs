namespace Application.ViewModel.Atendimento.Certidao.PJ
{
    using Domain.Logic.ConstantTypes;
    using Base;
    using Domain.Logic.ConstantTypes.Atendimento;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaCertidaoPJViewModel : BaseViewModel
    {
        public int? EmpresaPessoaID { get; set; }

        [Display(Name = "Nº da Certidão:")]
        public int? CertidaoPessoaJuridicaID { get; set; }

        [Display(Name = "Razão Social:")]
        public string RazaoSocial { get; set; }

        [Display(Name = "CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Data Início:")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Tipo da Certidão:")]
        public ETipoCertidaoPJConsulta? TipoCertidaoPJValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoPesquisaCertidaoPessoaJuridica? SituacaoValorID { get; set; }

        [Display(Name = "Nº do Processo:")]
        public string NumeroProtocolo { get; set; }

        public IEnumerable<ResultadoConsultaCertidaoPJViewModel> Certidoes { get; set; } = new List<ResultadoConsultaCertidaoPJViewModel>();
    }
}