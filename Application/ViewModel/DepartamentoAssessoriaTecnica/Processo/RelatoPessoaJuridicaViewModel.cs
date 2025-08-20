namespace Application.ViewModel.DepartamentoAssessoriaTecnica.Processo
{
    using Domain.Logic.ConstantTypes.Atendimento;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class RelatoPessoaJuridicaViewModel
    {
        public int RelatoID { get; set; }
        public decimal CapitalSocial { get; set; }
        public int NumeroDeEmpregados { get; set; }

        [Display(Name = "Pontuação Por N° de Empregados:")]
        public int PontuacaoNumeroEmpregados { get; set; }

        [Display(Name = "Pontuação Por Capital Social:")]
        public int PontuacaoCapitalSocial { get; set; }

        [Display(Name = "Grau de Risco:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public EGrauRisco? GrauRiscoValorID { get; set; }

        [Display(Name = "Total Geral da Pontuação:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? Pontuacao { get; set; }

        [Display(Name = "Data de Validade:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataValidade { get; set; }

        [Display(Name = "Restrição:")]
        public string RestricaoPJ { get; set; }

        public List<RelatoPessoaJuridicaItemViewModel> Itens { get; set; } = new List<RelatoPessoaJuridicaItemViewModel>();
    }
}