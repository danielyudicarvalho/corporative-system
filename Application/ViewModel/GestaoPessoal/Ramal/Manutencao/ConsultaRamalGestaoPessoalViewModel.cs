namespace Application.ViewModel.GestaoPessoal.Ramal.Manutencao
{
    using Administracao;
    using Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaRamalGestaoPessoalViewModel : BaseViewModel
    {

        [Display(Name = "Nome Colaborador:")]
        public string Nome { get; set; }

        [Display(Name = "Ramal:")]
        public int? Ramal { get; set; }

        [Display(Name = "Área Lotação:")]
        public int? AreaID { get; set; }
        public IEnumerable<AreaViewModel> AreasPai { get; set; } = new List<AreaViewModel>();

        [Display(Name = "Área Lotação Principal:")]
        public int? AreaPaiID { get; set; }
        public IEnumerable<AreaViewModel> Areas { get; set; } = new List<AreaViewModel>();

        public IEnumerable<ResultadoConsultaRamalGestaoPessoalViewModel> Ramais { get; set; } = new List<ResultadoConsultaRamalGestaoPessoalViewModel>();
    }
}