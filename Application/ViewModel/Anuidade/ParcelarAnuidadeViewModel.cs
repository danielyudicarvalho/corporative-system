namespace Application.ViewModel.Anuidade
{
    using Base;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Anuidade.Poco;
    using Domain.Logic.Entities.Cadastro;
    using FluentDateTime;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ParcelarAnuidadeViewModel : BaseViewModel
    {
        public int TituloID { get; set; }
        public int PessoaID { get; set; }
        public ETipoCriterioCobrancaAnuidade TipoCriterioCobrancaID { get; set; }
        public Pessoa Pessoa { get; set; }

        [Display(Name = "Quantidade de Parcelas:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? QuantidadeDeParcelas { get; set; }

        [Display(Name = "Parcela:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int Parcela { get; set; }

        [Display(Name = "Valor:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public decimal Valor { get; set; }

        [Display(Name = "Data de Vencimento:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime DataVencimento { get; set; }
        public decimal ValorMinimoParcela { get; set; }
        public bool ParcelamentoNaoPodeUltrapassarExercicio { get; set; }
        public DateTime UltimoDiaDoAno => DateTime.Today.LastDayOfYear();

        public Dictionary<int, List<ParcelaAnuidadePoco>> Parcelas { get; set; } = new Dictionary<int, List<ParcelaAnuidadePoco>>();
    }
}