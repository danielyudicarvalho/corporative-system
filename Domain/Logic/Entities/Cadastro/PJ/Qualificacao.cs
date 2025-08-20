namespace Domain.Logic.Entities.Cadastro.PJ
{
    using System.Collections.Generic;

    public class QualificacaoPJ
    {
        public QualificacaoPJ()
        {
            Naturezas = new List<NaturezaJuridica>();
        }

        public int QualificacaoPJID { get; set; }
        public string Nome { get; set; }

        public virtual ICollection<NaturezaJuridica> Naturezas { get; set; }
    }
}