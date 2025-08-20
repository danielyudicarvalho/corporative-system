namespace Application.ViewModel.Cadastro.ProfissionalSistema.Conselheiro.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class ConsultaConselheiroViewModel : BaseViewModel
    {
        [Display(Name = "CPF:")]
        public string Cpf { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoProfissionalSistemaConselheiro? SituacaoValorID { get; set; }

        [Display(Name = "Câmara:")]
        public int? AreaID { get; set; }
        public List<SelectListItem> Areas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Exercício Mandato:")]
        public int? ExercicioMandato { get; set; }

        public List<ResultadoConsultaConselheiroViewModel> Conselheiros { get; set; } = new List<ResultadoConsultaConselheiroViewModel>();
    }
}