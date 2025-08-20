namespace Application.ViewModel.GestaoPessoal.Colaborador.Manutencao
{
    using Administracao;
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaColaboradorViewModel : BaseViewModel
    {
        [Display(Name = "CPF:")]
        public string Cpf { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Lotação:")]
        public int? AreaID { get; set; }
        public IEnumerable<AreaViewModel> Lotacoes { get; set; } = new List<AreaViewModel>();

        [Display(Name = "Enquadramento:")]
        public int? CargoID { get; set; }
        public IEnumerable<CargoViewModel> Enquadramentos { get; set; } = new List<CargoViewModel>();

        [Display(Name = "Situação:")]
        public ESituacaoColaborador? SituacaoValorID { get; set; }

        public IEnumerable<ResultadoConsultaColaboradorViewModel> Colaboradores { get; set; } = new List<ResultadoConsultaColaboradorViewModel>();
    }
}