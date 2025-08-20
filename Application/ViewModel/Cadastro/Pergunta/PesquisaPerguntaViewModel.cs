using System.ComponentModel.DataAnnotations;
using System.Linq;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Cadastro.Pergunta
{
    public class PesquisaPerguntaViewModel : BaseViewModel
    {
        [StringLength(500, ErrorMessage = "Máximo 500 caracteres!")]
        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Display(Name = "Código pergunta:")]
        public int? PerguntaID { get; set; }

        [Display(Name = "Situação:")]
        public  ESituacaoPesquisa? SituacaoValorID { get; set; }

        public IQueryable<Domain.Logic.Entities.Cadastro.Pergunta> Perguntas { get; set; }
    }
}
