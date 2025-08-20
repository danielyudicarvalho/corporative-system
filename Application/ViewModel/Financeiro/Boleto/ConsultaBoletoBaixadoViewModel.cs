namespace Application.ViewModel.Financeiro.Boleto
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System;
    using Domain.Logic.ConstantTypes;

    public class ConsultaBoletoBaixadoViewModel
    {
        public ConsultaBoletoBaixadoViewModel()
        {
            TiposDeCriterioCobranca = new List<int>();
            TiposCriterioCobranca = new List<TipoCriterioCobrancaViewModel>();
        }

        [Display(Name = "Exibir todos os tipos de critérios?")]
        public bool ExibirTodos { get; set; }

        [Display(Name = "Selecionar todos?")]
        public bool SelecionarTodos { get; set; }

        [Display(Name = "Tipos de Critérios:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public List<int> TiposDeCriterioCobranca { get; set; }
        public List<TipoCriterioCobrancaViewModel> TiposCriterioCobranca { get; set; }

        [Display(Name = "Formato da Impressão:")]
        public EFormatoImpressao? FormatoImpressao { get; set; }

        [Display(Name = "Período de Baixa:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? PeriodoBaixaInicial { get; set; }

        [Display(Name = "Período de Baixa:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? PeriodoBaixaFinal { get; set; }
    }
}