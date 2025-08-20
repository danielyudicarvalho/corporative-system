namespace Application.ViewModel.Financeiro.Boleto
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    [Serializable]
    public class ConsultaBoletoViewModel : BaseViewModel
    {
        public bool EhExterno { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "ID Boleto:")]
        public int? BoletoID { get; set; }

        [Display(Name = "ID Título Financeiro:")]
        public int? TituloID { get; set; }

        [Display(Name = "Nosso Número:"), StringLength(20, ErrorMessage = "Máximo 20 dígitos!")]
        public string NossoNumero { get; set; }

        [Display(Name = "Situação Boleto:")]
        public ESituacaoBoleto? SituacaoValorIDBoleto { get; set; }

        [Display(Name = "Serviço:")]
        public int? ServicoID { get; set; }
        public List<SelectListItem> Servicos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Critério Cobrança:")]
        public ETipoCriterioCobranca? TipoCriterioCobrancaID { get; set; }

        [Display(Name = "Número ART:"), StringLength(13, ErrorMessage = "Máximo 13 caracteres!")]
        public string NumeroArt { get; set; }

        [Display(Name = "Id. Pagamento ART:")]
        public int? ArtID { get; set; }

        [Display(Name = "Tipo Protocolo:")]
        public ETipoProtocoloConsultaBoleto? TipoProtocolo { get; set; }

        [Display(Name = "Protocolo:")]
        public string Protocolo { get; set; }

        [Display(Name = "Valor Inicial:")]
        public decimal? ValorInicial { get; set; }

        [Display(Name = "Valor Final:")]
        public decimal? ValorFinal { get; set; }

        public List<VisualizarBoletoViewModel> Boletos { get; set; } = new List<VisualizarBoletoViewModel>();
    }
}