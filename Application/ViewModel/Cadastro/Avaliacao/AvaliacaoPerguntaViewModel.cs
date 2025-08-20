using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Cadastro.Avaliacao;

namespace Application.ViewModel.Cadastro.Avaliacao
{
    public class AvaliacaoPerguntaViewModel 
    {
        public Domain.Logic.Entities.Cadastro.Avaliacao.Avaliacao Avaliacao { get; set; }

        [Display(Name = "Perguntas:")]
        [Required(ErrorMessage = "Informe ao menos uma pergunta!")]
        public List<int> PerguntasSelecionadas { get; set; }

        [Display(Name = "Tipo Competência:")]
        [Required(ErrorMessage = "Informe o Tipo da Competência!")]
        public ETipoCompetencia? TipoCompetenciaValorID { get; set; }

        public IQueryable<AvaliacaoPergunta>  Perguntas { get; set; }
    }
}