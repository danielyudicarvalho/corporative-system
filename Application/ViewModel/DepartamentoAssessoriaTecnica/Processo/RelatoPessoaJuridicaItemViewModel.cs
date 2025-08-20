using System.ComponentModel.DataAnnotations;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;

namespace Application.ViewModel.DepartamentoAssessoriaTecnica.Processo
{
    public class RelatoPessoaJuridicaItemViewModel
    {
        public int RelatoPessoaJuridicaItemID { get; set; }
        public int RelatoPessoaJuridicaID { get; set; }
        public int ResponsavelTecnicoProcessoPessoaJuridicaID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoRelatoPessoaJuridicaItem? SituacaoValorID { get; set; }

        public ResponsavelTecnicoProcessoPessoaJuridica ResponsavelTecnicoProcessoPessoaJuridica { get; set; }
    }
}
