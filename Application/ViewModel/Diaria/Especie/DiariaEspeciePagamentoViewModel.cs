namespace Application.ViewModel.Diaria.Especie
{
    using System.Collections.Generic;
    using Base;
    using System;
    using Domain.Logic.ConstantTypes.Diaria;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes.Cadastro;
    public class DiariaEspeciePagamentoViewModel : BaseViewModel
    {
        [Display(Name = "Espécie:")]
        [Required(ErrorMessage = "Informe a Espécie!")]
        public EEspeciePagamento? EspecieValorID { get; set; }

        [Display(Name = "Tipo beneficiário:")]
        [Required(ErrorMessage = "Informe o Tipo beneficiário!")]
        public ETipoBeneficiario? TipoBeneficiarioValorID { get; set; }

        [Display(Name = "Valor:")]
        [Required(ErrorMessage = "Informe o Valor!")]
        public decimal? Valor { get; set; }

        [Display(Name = "Valor limite :")]
        [Required(ErrorMessage = "Informe o Valor limite!")]
        public decimal? ValorLimite { get; set; }

        [Display(Name = "Exercício:")]
        [Required(ErrorMessage = "Informe o Exercício!")]
        [Range(2020, 9999, ErrorMessage = "Informe um exercício válido!")]
        public int? Exercicio { get; set; } = DateTime.Today.Year;

        [Display(Name = "Data de validade:")]
        [Required(ErrorMessage = "Informe a Data de validade!")]
        public DateTime? DataValidade { get; set; }

        public EUF EUf { get; set; }
        public List<int> UfsSelecionadas { get; set; } = new List<int>();
    }
}
