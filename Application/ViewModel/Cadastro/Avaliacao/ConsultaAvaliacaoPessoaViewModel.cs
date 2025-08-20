using System.Linq;
using Application.ViewModel.Base;

namespace Application.ViewModel.Cadastro.Avaliacao
{
    public class ConsultaAvaliacaoPessoaViewModel : BaseViewModel
    {
        //[Display(Name = "Situação:")]
        //public ESituacaoAvaliacao? SituacaoValorID { get; set; }

        public IQueryable<Domain.Logic.Entities.Cadastro.Avaliacao.AvaliacaoPessoa> AvaliacoesPessoas { get; set; }
        
    }
}
