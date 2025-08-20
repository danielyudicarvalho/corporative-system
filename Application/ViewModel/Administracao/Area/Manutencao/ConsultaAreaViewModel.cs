namespace Application.ViewModel.Administracao.Area.Manutencao
{
    using Base;
    using Cadastro.Municipio;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaAreaViewModel : BaseViewModel
    {
        [Display(Name = "Sigla:")]
        public string Sigla { get; set; }

        [Display(Name = "E-mail:")]
        public string Email { get; set; }

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Display(Name = "Município:")]
        public int? MunicipioID { get; set; }
        public IEnumerable<MunicipioViewModel> MunicipiosMS { get; set; } = new List<MunicipioViewModel>();

        [Display(Name = "Situação:")]
        public ESituacaoArea? SituacaoValorID { get; set; }

        [Display(Name = "Área Principal:")]
        public int? AreaPaiID { get; set; }
        public IEnumerable<AreaViewModel> AreasPai { get; set; } = new List<AreaViewModel>();

        public IEnumerable<ResultadoConsultaAreaViewModel> Areas { get; set; } = new List<ResultadoConsultaAreaViewModel>();
    }
}