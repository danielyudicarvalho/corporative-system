using System.Collections.Generic;
using Domain.Logic.Entities.Cadastro.Avaliacao;

namespace Application.ViewModel.Cadastro.Avaliacao
{
    public class AvaliarViewModel
    {
        public AvaliarViewModel()
        {
            AvaliacaoRespostas = new List<AvaliacaoRespostaPessoa>();
        }

        public int AvaliacaoPessoaID { get; set; }
        public AvaliacaoPessoa AvaliacaoPessoa { get; set; }
        public List<AvaliacaoRespostaPessoa> AvaliacaoRespostas { get; set; }        
    }
}