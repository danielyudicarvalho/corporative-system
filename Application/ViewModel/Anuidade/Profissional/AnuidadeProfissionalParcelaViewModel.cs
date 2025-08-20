namespace Application.ViewModel.Anuidade.Profissional
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Financeiro.Boleto;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class AnuidadeProfissionalParcelaViewModel : BaseViewModel
    {
        public int AnuidadeProfissionalParcelaID { get; set; }
        public int AnuidadeProfissionalID { get; set; }

        [Display(Name = "Valor Devido:")]
        public decimal ValorDevido { get; set; }

        [Display(Name = "Dt Pagamento:")]
        public DateTime? DataPagamento { get; set; }

        [Display(Name = "Dt Vencimento:")]
        public DateTime DataVencimento { get; set; }

        [Display(Name = "Nº Parcela:")]
        public int NumeroParcela { get; set; }

        [Display(Name = "Valor Pago:")]
        public decimal ValorPago { get; set; }

        [Display(Name = "Dt envio:")]
        public DateTime? DataEnvioRecebimento { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoEnvioRecebimento SituacaoEnvioRecebimentoValorID { get; set; }
        public int? BoletoID { get; set; }

        [Display(Name = "Dt Pagamento Baixa Manual:")]
        public DateTime? DataPagamentoBaixaManual { get; set; }

        [Display(Name = "Dt Validade Pagamento Manual:")]
        public DateTime? DataValidadePagamentoBaixaManual { get; set; }

        [Display(Name = "Usuário Pagamento Manual:")]
        public int? UsuarioIDDataPagamentoBaixaManual { get; set; }

        [Display(Name = "Dt Atualização:")]
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Usuário Atualização:")]
        public int? UsuarioAtualizacaoID { get; set; }

        [Display(Name = "Parcela está paga?")]
        public bool ParcelaEstaPaga { get; internal set; }

        [Display(Name = "Pagou valor menor que o valor do boleto?")]
        public bool PagouValorMenorQueValorDoBoleto { get; internal set; }

        [Display(Name = "Parcela esta paga?:")]
        public bool ParcelaEstaAtrasada { get; internal set; }

        [Display(Name = "Pode realizar baixa manual?:")]
        public bool PodeRealizarBaixaManual { get; internal set; }

        [Display(Name = "Situação da Baixa:")]
        public ESituacaoBaixaAnuidade? SituacaoBaixaValorID { get; set; }

        [Display(Name = "Nosso Número:")]
        public string NossoNumero { get; set; }

        public string Origem => string.IsNullOrEmpty(NossoNumero) ? "eCrea" : "Legado";

        public bool PermiteGerarBoletoPorGuias { get; protected set; }
        public AnuidadeProfissionalViewModel AnuidadeProfissional { get; set; }
        public BoletoViewModel Boleto { get; set; }
    }
}