namespace Application.ViewModel.Financeiro.Boleto.WbsBancos
{
    using Base;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.ConstantTypes.Financeiro;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class TransmissaoBoletoBancoViewModel : BaseViewModel
    {
        public int? BoletoID { get; set; }

        [Display(Name = "Operação:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EOperacaoTransmissaoBoletoBanco? OperacaoTransmissaoBoleto { get; set; }

        [Display(Name = "Data Início:")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "A partir do valor:")]
        public decimal? Valor { get; set; }

        [Display(Name = "Nosso Número:")]
        public string NossoNumero { get; set; }

        [Display(Name = "Quantidade Máx. de Boletos:")]
        public int? Quantidade { get; set; }

        [Display(Name = "Banco:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EBancoFiltroPesquisa? EBanco { get; set; }

        public List<BoletoWbsBancoViewModel> BoletosComErros { get; set; } = new List<BoletoWbsBancoViewModel>();
    }
}