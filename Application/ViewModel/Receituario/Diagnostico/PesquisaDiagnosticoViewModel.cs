using System.ComponentModel.DataAnnotations;
using System.Linq;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Receituario.Diagnostico
{
    public class PesquisaDiagnosticoViewModel: BaseViewModel
    {
        public int CodigoDiagnosticoIagroID { get; set; }
     
        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoPesquisaPessoa? SituacaoValorID { get; set; }

        public IQueryable<Domain.Logic.Entities.Receituario.Diagnostico> Diagnosticos { get; set; }

    }
}
