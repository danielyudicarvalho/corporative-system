namespace Domain.Logic.Entities.Cadastro.PJ
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using System.Collections.Generic;
    using System.Linq;

    public class NaturezaJuridica
    {
        public NaturezaJuridica()
        {
            Qualificacoes = new List<QualificacaoPJ>();
        }

        public int NaturezaJuridicaID { get; set; }
        public string Codigo { get; set; }
        public string Nome { get; set; }
        public int GrupoNaturezaValorID { get; set; }

        public virtual ICollection<QualificacaoPJ> Qualificacoes { get; set; }

        public List<ENaturezaJuridica> ObterNaturezasEireli()
        {
            return new[]
            {
                ENaturezaJuridica.EMPRESA_INDIVIDUAL_DE_RESPONSABILIDADE_LIMITADA_____DE_NATUREZA_EMPRESÁRIA_________,
                ENaturezaJuridica.EMPRESA_INDIVIDUAL_DE_RESPONSABILIDADE_LIMITADA_____DE_NATUREZA_SIMPLES_________,
                ENaturezaJuridica.EMPRESÁRIO_____INDIVIDUAL_________
            }.ToList();
        }
    }
}