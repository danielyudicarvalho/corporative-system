using System;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Anuidade.Empresa
{
    public class BaixaAnuidadeParcelaEmpresaViewModel
    {
        public int EmpresaSistemaID { get; set; }
        public int TituloID { get; set; }

        [Display(Name = "Exercício:")]
        public string Exercicio { get; set; }

        [Display(Name = "Nº Parcela:")]
        public int NumeroParcela { get; set; }

        [Display(Name = "Data do Pagamento:")]
        [Required(ErrorMessage = "Informe a Data do Pagamento!")]
        public DateTime? DataPagamento { get; set; }

        [Display(Name = "Valor do Pagamento:")]
        [Required(ErrorMessage = "Informe o Valor Pago!")]
        public decimal? ValorPago { get; set; }

    }
}
