using System.Collections.Generic;

namespace Core.Logic.Cadastro
{
    public class QualificacaoPJ
    {
        public QualificacaoPJ()
        {
        }

        public int QualificacaoPJID { get; set; }        
        public string Nome { get; set; }

        public virtual ICollection<NaturezaJuridica> Naturezas { get; set; }
    }
}