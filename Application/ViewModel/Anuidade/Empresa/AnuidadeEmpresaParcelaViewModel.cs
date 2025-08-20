namespace Application.ViewModel.Anuidade.Empresa
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Financeiro.Boleto;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class AnuidadeEmpresaParcelaViewModel : BaseViewModel
    {
        public int AnuidadeEmpresaParcelaID { get; set; }
        public int AnuidadeEmpresaID { get; set; }
        public DateTime? DataPagamento { get; set; }
        public DateTime DataVencimento { get; set; }
        public int NumeroParcela { get; set; }
        public decimal ValorPago { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public int? BoletoID { get; set; }
        public DateTime? DataPagamentoBaixaManual { get; set; }
        public DateTime? DataValidadePagamentoBaixaManual { get; set; }
        public int? UsuarioIDDataPagamentoBaixaManual { get; set; }
        public ESituacaoAnuidade SituacaoValorID { get; set; }
        public bool ParcelaEstaPaga { get; internal set; }
        public bool PagouValorMenorQueValorDoBoleto { get; internal set; }
        public bool ParcelaEstaAtrasada { get; internal set; }
        public bool PodeRealizarBaixaManual { get; internal set; }

        [Display(Name = "Valor Devido:")]
        public decimal ValorDevido { get; set; }

        [Display(Name = "Situação da Baixa:")]
        public ESituacaoBaixaAnuidade? SituacaoBaixaValorID { get; set; }

        [Display(Name = "Nosso Número:")]
        public string NossoNumero { get; set; }

        public string Origem => string.IsNullOrEmpty(NossoNumero) ? "eCrea" : "Legado";
        public AnuidadeEmpresaViewModel AnuidadeEmpresa { get; set; }
        public BoletoViewModel Boleto { get; set; }
    }
}