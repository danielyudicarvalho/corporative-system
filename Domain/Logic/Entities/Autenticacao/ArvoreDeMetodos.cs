using System.Collections.Generic;
using System.Linq;
using Domain.Logic.ConstantTypes;

namespace Domain.Logic.Entities.Autenticacao
{
    public class ArvoreDeMetodos
    {
        private Metodo _metodoPai;
        private List<Metodo> _metodosFilhos;

        public ArvoreDeMetodos()
        {
            _metodosFilhos = new List<Metodo>();
        }


        public ArvoreDeMetodos(Metodo metodoPai)
        {
            _metodoPai = metodoPai;
            _metodosFilhos = new List<Metodo>();
        }

        /// <summary>
        /// Recebe na instancia do objeto os métodos filhos da action
        /// </summary>
        public ArvoreDeMetodos(Metodo metodoPai, List<Metodo> metodosFilhos)
        {
            _metodosFilhos = metodosFilhos;
            _metodoPai = metodoPai;
        }

        /// <summary>
        /// Recebe o metodo pai e os métodos filhos
        /// </summary>
        public void CriaArvoreMetodos(Metodo metodoPai, List<Metodo> metodos)
        {
            _metodoPai = metodoPai;
            _metodosFilhos = metodos;
        }

        /// <summary>
        /// Recebe os métodos filhos
        /// </summary>
        public void CriaArvoreMetodos(List<Metodo> metodos)
        {
            _metodosFilhos = metodos;
        }

        /// <summary>
        /// Retorna o metodo Pai
        /// </summary>
        public Metodo ObtemMetodoPai()
        {
            return _metodoPai;
        }

        /// <summary>
        /// Retorna os métodos filhos da action
        /// </summary>
        public List<Metodo> ObtemMetodosFilhos()
        {
            return _metodosFilhos;
        }

        /// <summary>
        /// Remove todos os metodos filhos da arvore
        /// </summary>
        public void EsvaziaArvoreMetodosFilhos()
        {
            _metodoPai = null;
            _metodosFilhos.Clear();
        }

        /// <summary>
        /// Adiciona um método filho a árvore.
        /// </summary>
        public void AdicionaMetodoFilho(Metodo metodo)
        {
            _metodosFilhos.Add(metodo);
        }

        /// <summary>
        /// Verifica se o método é pai dos metodos que estão na árvore
        /// </summary>
        public bool MetodoEhPai(Metodo metodo)
        {
            return _metodosFilhos.Any(x => x.MetodoPaiID.Equals(metodo.MetodoID));
        }

        /// <summary>
        /// Verifica se uma action está contida na árvore de métodos filhos
        /// </summary>
        public bool ContemMetodo(string acao)
        {
            return (_metodosFilhos.Any(x => x.Acao.Equals(acao)));
        }

        /// <summary>
        /// Verifica se uma action está contida na árvore de métodos e possui Status Ativo
        /// </summary>
        public bool ContemMetodoAtivo(string acao)
        {
            return _metodosFilhos.Any(x => x.Acao.Equals(acao) && x.SituacaoID.Equals(ESituacao.ATIVO));
        }

        /// <summary>
        /// Obtem o método filho que possui a action, passada como parametro, e esta ativo
        /// </summary>
        public Metodo ObtemMetodoAtivo(string acao)
        {
            return _metodosFilhos.FirstOrDefault(x => x.Acao.Equals(acao) && x.SituacaoID.Equals(ESituacao.ATIVO));
        }
    }
}
