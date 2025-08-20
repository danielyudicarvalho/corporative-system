using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes.Financeiro;

namespace Application.ViewModel.Anuidade
{
    public class ConsultaAnuidadeViewModel : BaseViewModel
    {
        public ConsultaAnuidadeViewModel()
        {
            Pesquisa = new List<AnuidadeViewModel>();
        }

        [Display(Name = "Exercício:")]
        public int? Exercicio { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Tipo:")]
        public ETipoCriterioCobrancaAnuidade? TipoCriterioCobrancaID { get; set; }

        public IEnumerable<AnuidadeViewModel> Pesquisa { get; set; }
    }
}
