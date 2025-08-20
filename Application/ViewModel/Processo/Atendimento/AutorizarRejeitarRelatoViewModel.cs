namespace Application.ViewModel.Processo.Atendimento
{
    using System;
    using System.Web.Mvc;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes;
    using Base;
    public class AutorizarRejeitarRelatoViewModel : BaseViewModel
    {
        public int ProcessoID { get; set; }
        public int HistoricoRelatoID { get; set; }

        [Display(Name = "Situação:")]
        [Required(ErrorMessage = "Informe a Situação!")]
        public ESituacaoAutorizacaoRelato? SituacaoAutorizacao { get; set; }

        [Display(Name = "Motivo:"),AllowHtml]
        [Required(ErrorMessage = "Informe o Motivo!")]
        public string Motivo { get; set; }

        [Display(Name = "Protocólo:")] 
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Serviço:")]
        public string Servico { get; set; }

        [Display(Name = "Solicitante:")]
        public string Pessoa { get; set; }

        [Display(Name = "Responsável pela Solicitação:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Data de Cadastro:")]
        public DateTime DataCadastro { get; set; }

    }
}
