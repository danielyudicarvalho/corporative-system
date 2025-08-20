namespace Application.ViewModel.Receituario.BlocoReceitaAgronomica
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaBlocoReceitaAgronomicaViewModel : BaseViewModel
    {
        [Display(Name = "CPF do Profissional:")]
        public string CpfProfissional { get; set; }

        [Display(Name = "Nome do Profissional:")]
        public string NomeProfissional { get; set; }

        [Display(Name = "Número do Registro/Visto:")]
        public string NumeroRegistroVisto { get; set; }

        [Display(Name = "Número da ART:")]
        public string NumeroArt { get; set; }

        [Display(Name = "Número da Receita:")]
        public string NumeroReceita { get; set; }

        [Display(Name = "Período Emissão Inicial:")]
        public DateTime? PeriodoEmissaoInicial { get; set; }

        [Display(Name = "Período Emissão Final:")]
        public DateTime? PeriodoEmissaoFinal { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoBlocoReceitaAgronomica? SituacaoValorID { get; set; }

        public List<ResultadoConsultaBlocoReceitaAgronomicaViewModel> Blocos { get; set; } = new List<ResultadoConsultaBlocoReceitaAgronomicaViewModel>();
    }
}