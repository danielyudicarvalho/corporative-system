using System.Collections.Generic;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Cadastro.PJ;

namespace Application.ViewModel.Cadastro.Pessoa.EntidadeClasse
{
    public class AssociarModalidadeEntidadeClasse
    {
        public EModalidadeCurso ModalidadeCurso { get; set; }

        public PessoaJuridica EntidadeClasse { get; set; }

        public List<int> Selecionadas { get; set; }
    }
}