namespace Application.ViewModel.RecuperacaoCredito.Passo3
{
    using Domain.Logic.Entities.RecuperacaoCredito;
    using Passo2;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class RecuperacaoCreditoPasso3ViewModel : RecuperacaoCreditoPasso2ViewModel
    {
        public int QuantidadeMaximaParcelamento { get; set; }
        public decimal ValorMinimoParcelaPF => RecuperacaoCreditoParcela.ValorMinimoParcelaPF;
        public decimal ValorMinimoParcelaPJ => RecuperacaoCreditoParcela.ValorMinimoParcelaPJ;

        [Display(Name = "Valor Juros de Mora:")]
        public decimal? ValorTotalJuros { get; set; }

        [Display(Name = "Quantidade de Parcelas:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? QuantidadeParcelas { get; set; }

        [Display(Name = "Data de Vencimento da Primeira Parcela:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataVencimentoPrimeiraParcela { get; set; }

        public List<SelectListItem> QuantidadeMaximaParcelamentoSelectList()
        {
            var lista = new List<SelectListItem>();
            for (var i = 1; i <= QuantidadeMaximaParcelamento; i++)
            {
                lista.Add(new SelectListItem { Value = i.ToString(), Text = i.ToString() });
            }
            return lista;
        }

        public List<RecuperacaoCreditoPasso3ParcelaViewModel> Parcelas { get; set; } = new List<RecuperacaoCreditoPasso3ParcelaViewModel>();
    }
}