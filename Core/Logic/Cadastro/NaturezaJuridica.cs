using System.Collections.Generic;

namespace Core.Logic.Cadastro
{
    public class NaturezaJuridica
    {
        public NaturezaJuridica() { }

        public int NaturezaJuridicaID { get; set; }
        public string Codigo { get; set; }
        public string Nome { get; set; }
        public int GrupoNaturezaValorID { get; set; }

        public virtual ICollection<QualificacaoPJ> Qualificacoes { get; set; }
    }
}