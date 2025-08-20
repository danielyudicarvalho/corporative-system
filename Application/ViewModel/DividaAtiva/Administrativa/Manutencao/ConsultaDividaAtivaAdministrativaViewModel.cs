namespace Application.ViewModel.DividaAtiva.Administrativa.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class ConsultaDividaAtivaAdministrativaViewModel : BaseViewModel
    {
        [Display(Name = "Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Tipo de processo:")]
        public ETipoProcessoDividaAtiva? TipoProcessoValorID { get; set; }

        [Display(Name = "CPF/CNPJ Interessado/Autuado:")]
        public string CpfCnpjInteressado { get; set; }

        [Display(Name = "Nome Interessado/Autuado:")]
        public string NomeInteressado { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDividaAtiva? SituacaoValorID { get; set; }

        [Display(Name = "Situação da Postagem:")]
        public ESituacaoPostagem? SituacaoPostagemValorID { get; set; }

        [Display(Name = "Situação do pagamento:")]
        public ESituacaoPagamentoDividaAtivaCobranca? SituacaoPagamentoValorID { get; set; }

        [Display(Name = "Dt Início Prescrição:")]
        public DateTime? DataInicioPrescricao { get; set; }

        [Display(Name = "Dt Final Prescrição:")]
        public DateTime? DataFimPrescricao { get; set; }

        [Display(Name = "Dt Início Cadastro:")]
        public DateTime? DataInicioCadastro { get; set; }

        [Display(Name = "Dt Final Cadastro:")]
        public DateTime? DataFimCadastro { get; set; }

        [Display(Name = "Natureza:")]
        public ENaturezaProcessoAdministrativo? NaturezaProcesso { get; set; }

        [Display(Name = "Situação do Processo Adm:")]
        public ESituacaoProcessoAdministrativo? SituacaoProcessoAdministrativoValorID { get; set; }


        [Display(Name = "Motivo Processo Adm:")]
        public int? ProcessoMotivoID { get; set; }
        public IList<SelectListItem> Motivos { get; set; } = new List<SelectListItem>();

        [Display (Name ="Possui intenção de pagamento?")]
        public EBoleano? PossuiPagamento { get; set; }

        [Display(Name = "Possui Parcelamento?")]
        public EBoleano? PossuiParcelamento { get; set; }

        [Display(Name = "Exercício:")]
        public int? Exercicio { get; set; }


        public IEnumerable<ResultadoConsultaDividaAtivaAdministrativaViewModel> Dividas { get; set; }
    }
}
